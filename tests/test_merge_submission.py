import base64
import gzip
import hashlib
import json
import os
import sys
import tempfile
import unittest

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, os.path.join(ROOT, "scripts"))

import merge_submission as ms  # noqa: E402


def make_seed(seed=1, prefix="S-FRZ", cluster_path="clusters/SandstoneFrozen",
              world_id="worlds/SandstoneFrozen", dlc_flags="", story="0", mixing="0"):
    return {
        "schemaVersion": 1,
        "clusterPrefix": prefix,
        "clusterPath": cluster_path,
        "clusterName": "冰霜星体",
        "seed": seed,
        "coordinate": f"{prefix}-{seed}-0-{story}-{mixing}",
        "storyCode": story,
        "mixingCode": mixing,
        "dlcFlags": dlc_flags,
        "author": "tester",
        "submittedAt": "2026-01-01T00:00:00Z",
        "traitSummary": "",
        "poiSummary": "",
        "note": "",
        "planets": [
            {
                "worldIndex": 0,
                "worldId": world_id,
                "worldName": "冰霜星体",
                "poisScanned": True,
                "traits": [],
                "traitIds": [],
                "pois": [],
            }
        ],
    }


def write_shard(root, prefix, seeds, updated_at="2026-01-01T00:00:00Z"):
    data_dir = os.path.join(root, "data")
    os.makedirs(data_dir, exist_ok=True)
    doc = {
        "schemaVersion": 1,
        "clusterPrefix": prefix,
        "updatedAt": updated_at,
        "count": len(seeds),
        "seeds": seeds,
    }
    path = os.path.join(data_dir, f"{prefix}.json")
    with open(path, "w", encoding="utf-8") as f:
        json.dump(doc, f, ensure_ascii=False)
    return path


def write_gz_shard(root, prefix, seeds, updated_at="2026-01-01T00:00:00Z"):
    data_dir = os.path.join(root, "data")
    os.makedirs(data_dir, exist_ok=True)
    doc = {
        "schemaVersion": 1,
        "clusterPrefix": prefix,
        "updatedAt": updated_at,
        "count": len(seeds),
        "seeds": seeds,
    }
    path = os.path.join(data_dir, f"{prefix}.json.gz")
    with gzip.open(path, "wt", encoding="utf-8") as f:
        json.dump(doc, f, ensure_ascii=False)
    return path


def write_bad(root, prefix, by_dlc):
    bad_dir = os.path.join(root, "data", "bad")
    os.makedirs(bad_dir, exist_ok=True)
    doc = {
        "schemaVersion": 1,
        "clusterPrefix": prefix,
        "updatedAt": "2026-01-01T00:00:00Z",
        "count": sum(len(v) for v in by_dlc.values()),
        "byDlc": by_dlc,
    }
    path = os.path.join(bad_dir, f"{prefix}.json")
    with open(path, "w", encoding="utf-8") as f:
        json.dump(doc, f)
    return path


def sha(path):
    with open(path, "rb") as f:
        return hashlib.sha256(f.read()).hexdigest()


class PayloadTests(unittest.TestCase):
    def test_gzip_marker(self):
        payload = {"schemaVersion": 1, "seeds": []}
        packed = gzip.compress(json.dumps(payload).encode("utf-8"), mtime=0)
        body = "[seed-db-gzip]" + base64.b64encode(packed).decode() + "[/seed-db-gzip]"
        self.assertEqual(ms.extract_json_payload(body), payload)

    def test_json_marker_and_fence(self):
        self.assertEqual(
            ms.extract_json_payload('[seed-db-json]{"a": 1}[/seed-db-json]'), {"a": 1}
        )
        self.assertEqual(ms.extract_json_payload('前言\n```json\n{"a": 2}\n```'), {"a": 2})

    def test_empty_body_rejected(self):
        with self.assertRaises(ValueError):
            ms.extract_json_payload("   ")

    def test_decompression_limit(self):
        original = ms.MAX_DECOMPRESSED_BYTES
        try:
            ms.MAX_DECOMPRESSED_BYTES = 64
            packed = gzip.compress(b'{"seeds":[' + b"0" * 256 + b"]}", mtime=0)
            body = "[seed-db-gzip]" + base64.b64encode(packed).decode() + "[/seed-db-gzip]"
            with self.assertRaises(ValueError):
                ms.extract_json_payload(body)
        finally:
            ms.MAX_DECOMPRESSED_BYTES = original


class NormalizationTests(unittest.TestCase):
    def test_dlc_key_keeps_all_tokens(self):
        self.assertEqual(
            ms.normalize_dlc_key("DLC5_ID, EXPANSION1_ID,DLC2_ID"),
            "DLC2_ID,DLC5_ID,EXPANSION1_ID",
        )
        self.assertEqual(ms.normalize_dlc_key(""), "")

    def test_dedup_key_includes_dlc(self):
        a = make_seed(seed=7, dlc_flags="EXPANSION1_ID")
        b = make_seed(seed=7, dlc_flags="")
        self.assertNotEqual(ms.dedup_key(a), ms.dedup_key(b))

    def test_cluster_namespace_consistency(self):
        ok = make_seed(cluster_path="dlc2::clusters/CeresClassicCluster",
                       world_id="expansion1::worlds/CeresBaseGameAsteroid")
        self.assertIsNone(ms.validate_cluster_consistency(ok))

        bad_world = make_seed(cluster_path="dlc2::clusters/CeresClassicCluster",
                              world_id="dlc5::worlds/AquaticBaseGameAsteroid")
        self.assertIn("not valid", ms.validate_cluster_consistency(bad_world))

        bad_cluster = make_seed(cluster_path="dlc9::clusters/Unknown")
        self.assertIn("Unknown", ms.validate_cluster_consistency(bad_cluster))

        base_with_dlc_world = make_seed(cluster_path="clusters/SandstoneFrozen",
                                        world_id="dlc2::worlds/CeresBaseGameAsteroid")
        self.assertIn("not valid", ms.validate_cluster_consistency(base_with_dlc_world))


class MergeTests(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.root = self.tmp.name

    def tearDown(self):
        self.tmp.cleanup()

    def test_duplicate_submission_does_not_rewrite(self):
        seed = make_seed(seed=1)
        path = write_shard(self.root, "S-FRZ", [seed])
        ms.rebuild_manifest(self.root)
        before = (sha(path), sha(os.path.join(self.root, "manifest.json")))

        result = ms.merge_submission(self.root, {"schemaVersion": 1, "seeds": [seed]})

        self.assertTrue(result["ok"])
        self.assertEqual(result["merged"], 1)
        self.assertEqual(before, (sha(path), sha(os.path.join(self.root, "manifest.json"))))

    def test_new_seed_writes_plain_json(self):
        seed = make_seed(seed=1)
        write_shard(self.root, "S-FRZ", [seed])
        ms.rebuild_manifest(self.root)

        new_seed = make_seed(seed=2)
        result = ms.merge_submission(self.root, {"schemaVersion": 1, "seeds": [new_seed]})

        self.assertTrue(result["ok"])
        self.assertEqual(result["added"], 1)
        self.assertTrue(os.path.isfile(os.path.join(self.root, "data", "S-FRZ.json")))
        self.assertFalse(os.path.isfile(os.path.join(self.root, "data", "S-FRZ.json.gz")))

        with open(os.path.join(self.root, "manifest.json"), encoding="utf-8") as f:
            manifest = json.load(f)
        item = manifest["clusters"][0]
        self.assertEqual(item["file"], "data/S-FRZ.json")
        self.assertEqual(manifest["totalSeeds"], 2)

    def test_blacklisted_seed_rejected(self):
        write_bad(self.root, "S-FRZ", {"": [5]})
        seed = make_seed(seed=5)
        result = ms.merge_submission(self.root, {"schemaVersion": 1, "seeds": [seed]})
        self.assertFalse(result["ok"])
        self.assertIn("Blacklisted", result["errors"][0])

    def test_untrusted_bad_seeds_ignored(self):
        good = make_seed(seed=1)
        payload = {"schemaVersion": 1, "seeds": [good], "badSeeds": [
            {"clusterPrefix": "S-FRZ", "seed": 99, "dlcFlags": ""}
        ]}
        result = ms.merge_submission(self.root, payload, allow_bad_seeds=False)
        self.assertTrue(result["ok"])
        self.assertEqual(result["addedBad"], 0)
        self.assertTrue(any("not a repository collaborator" in e for e in result["errors"]))
        self.assertFalse(os.path.exists(os.path.join(self.root, "data", "bad", "S-FRZ.json")))

    def test_trusted_bad_seed_purges_existing(self):
        write_shard(self.root, "S-FRZ", [make_seed(seed=1), make_seed(seed=2)])
        ms.rebuild_manifest(self.root)
        payload = {"schemaVersion": 1, "seeds": [], "badSeeds": [
            {"clusterPrefix": "S-FRZ", "seed": 2, "dlcFlags": ""}
        ]}
        result = ms.merge_submission(self.root, payload, allow_bad_seeds=True)
        self.assertTrue(result["ok"])
        self.assertEqual(result["purgedGood"], 1)
        with open(os.path.join(self.root, "data", "S-FRZ.json"), encoding="utf-8") as f:
            doc = json.load(f)
        self.assertEqual([s["seed"] for s in doc["seeds"]], [1])

    def test_corrupt_bad_file_raises(self):
        bad_dir = os.path.join(self.root, "data", "bad")
        os.makedirs(bad_dir)
        with open(os.path.join(bad_dir, "S-FRZ.json"), "w", encoding="utf-8") as f:
            f.write("{not json")
        with self.assertRaises(ValueError):
            ms.load_bad_map(self.root, "S-FRZ")

    def test_manifest_is_idempotent(self):
        write_shard(self.root, "S-FRZ", [make_seed(seed=1)])
        first = ms.rebuild_manifest(self.root)
        path = os.path.join(self.root, "manifest.json")
        before = sha(path)
        second = ms.rebuild_manifest(self.root)
        self.assertEqual(first["updatedAt"], second["updatedAt"])
        self.assertEqual(before, sha(path))

    def test_legacy_gzip_shard_migrated(self):
        seed = make_seed(seed=1)
        data_dir = os.path.join(self.root, "data")
        gz_path = write_gz_shard(self.root, "S-FRZ", [seed])

        manifest = ms.rebuild_manifest(self.root)

        self.assertFalse(os.path.exists(gz_path))
        self.assertTrue(os.path.isfile(os.path.join(data_dir, "S-FRZ.json")))
        self.assertEqual(manifest["clusters"][0]["file"], "data/S-FRZ.json")
        self.assertEqual(manifest["totalSeeds"], 1)


if __name__ == "__main__":
    unittest.main()
