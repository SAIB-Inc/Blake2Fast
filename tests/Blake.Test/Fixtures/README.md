# Public Cardano regression fixtures

All transaction bodies and block headers below are public **Cardano preprod** data. The binary fixtures are committed here and embedded in the test assembly; no external workspace or local generator is required to run the tests. Expected BLAKE2b-256 body/header digests are independently checked with `hashlib.blake2b(data, digest_size=32)` and are the public transaction/header identifiers below.

## Transaction bodies (preprod)

| Fixture | Transaction id (BLAKE2b-256 of the serialized body) |
|---|---|
| `transfer-direct.body.cbor` | `54439784ea11b89f3ce3b696e37699666bb30cefd870c1610998e9e8f65e895e` |
| `transfer-ouroboros.body.cbor` | `cdd34e23d6e866bcb60cdfd4d2ec195ec7755a2d10ab530de0391ba9620a062a` |
| `transfer-kupmios-deposit.body.cbor` | `5f3cbcc9cbcf620be453bb8da8c49dfcc00da12d64136c8ffb0ac3b072968fdb` |
| `script-spend.body.cbor` | `ac981dcdb75d942c0f9041af458d7d0d85983bc7cef6107387cab3c004bd61a1` |

## Block headers (preprod)

These are exact serialized header bytes, not re-encoded objects. The block number and absolute slot are encoded in the header body; the header hash publicly identifies the block.

| Fixture | Block number | Slot | Header hash (BLAKE2b-256) |
|---|---:|---:|---|
| `header-00.cbor` | 5414989 | 139055739 | `e5c46f069110d4f8d00a126fd06a783c0eb0a72fe4b9b60be3b3701b1d0b538b` |
| `header-14.cbor` | 5415003 | 139056081 | `22a529090ab5808cb10d26711a692370818bb81290c76dc4ebe916b97c528390` |
| `header-29.cbor` | 5415018 | 139056433 | `2ce35f9f072bcd0532f1e44c70cb83d9035e2c9bfa04048c4c8494ddecf780fd` |

## Published digest vectors and additional oracles

The Linux primary vectors are published in `torvalds/linux`, tag `v6.12`, `crypto/testmgr.h`, `blake2b_160_tv_template[0..1]` and `blake2b_256_tv_template[0..1]`. The additional fixed 20/28/32-byte boundary cases are independent Python oracles, not claimed as published values. The original BLAKE2/BLAKE3 KAT resources are unchanged.

CIP-19 is published by `cardano-foundation/CIPs`, commit `a4068a577790e7b17d2d6f00f6e54990cfcb7955`, file `CIP-0019/README.md`. Raw lines 95/144 define BLAKE2b-224 verification-key hashes; lines 190/191 publish payment/stake keys; lines 203/215 and 205/217 publish their mainnet/testnet enterprise/reward addresses. Tests checksum-decode those published keys and addresses and compare `HashData(28, vk)` directly with each address's 28-byte credential. Expected values therefore originate in published addresses, not Python oracles.

The same CIPs commit, file `CIP-0188/README.md`, raw lines 234–236, publishes the 529-byte artifact's BLAKE2b-256 fingerprint and the explicit BLAKE2b-224 template hash of `0x03 || unapplied_script_bytes`. The embedded `cip188-ToaV1.uplc` is the public artifact from `en7angled/toa`, commit `5f6bdaa1dc089ee85b0ac1691cbe959d6eca7c51`, path `validators/ToaV1.uplc`. Both published fingerprints are asserted; this input is never executed.

`cip188-ToaV1.LICENSE.txt` preserves the reference author's MIT copyright/permission notice. This third-party test-input notice does not alter SAIB.Blake2Fast's existing licence expression, authors or copyright metadata.
