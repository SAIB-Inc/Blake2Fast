// Copyright © Clinton Ingram and Contributors.  Licensed under the MIT License.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using Xunit;
using Xunit.Abstractions;
using Blake2Fast;

namespace BlakeTest;

public class ChrysalisHashDataTest(ITestOutputHelper output)
{
	// Published primary vectors: Linux v6.12 crypto/testmgr.h, blake2b_160/256_tv_template.
	// https://github.com/torvalds/linux/blob/v6.12/crypto/testmgr.h
	[Theory]
	[InlineData(20, 0, "3345524abf6bbe1809449224b5972c41790b6cf2")]
	[InlineData(20, 64, "11cc6661e922b0e407e0a57249c38d4ff76d8ec8")]
	[InlineData(32, 7, "9df14b7248764a869197c35e392d2a6d6fdc5b79d597297920fd3f1491b442d2")]
	[InlineData(32, 256, "39a7eb9fedc19aabc83425c6755dd90e6f9d0c804964a1f4aaeea3b9fb599835")]
	public void PublishedUnkeyedOneShotVector(int digestBytes, int inputLength, string expected)
	{
		byte[] data = Enumerable.Range(0, inputLength).Select(i => (byte)i).ToArray();
		Assert.Equal(expected, Convert.ToHexString(Blake2b.HashData(digestBytes, data.AsSpan())).ToLowerInvariant());
	}

	// RFC 7693 permits variable output sizes; independent CPython hashlib oracle.
	// Fixed expected values include all three Chrysalis digest sizes and block boundaries.
	[Theory]
	[InlineData(20, 0, "3345524abf6bbe1809449224b5972c41790b6cf2")]
	[InlineData(20, 1, "082ad992fb76871c33a1b9993a082952feaca5e6")]
	[InlineData(20, 3, "147420788d27f83264eb55bad410d304540a21d9")]
	[InlineData(20, 127, "535975c8d8c5dd9ed14a9204757b06783dd7b1fb")]
	[InlineData(20, 128, "e6992372ab022447b34f6d6032fbab707a11adef")]
	[InlineData(20, 129, "a7bf25f1599102ab631e3052e8303a2c097d1a7e")]
	[InlineData(20, 255, "db5a3ce0593548c3931b518da2f02c0550694841")]
	[InlineData(20, 256, "2433af65183f411941345962733a8860df650139")]
	[InlineData(28, 0, "836cc68931c2e4e3e838602eca1902591d216837bafddfe6f0c8cb07")]
	[InlineData(28, 1, "0d94e174732ef9aae73f395ab44507bfa983d65023c11a951f0c32e4")]
	[InlineData(28, 3, "495734948024c1ac1cc6dce8d3ab2aad5b8c4194203aaaa460af9437")]
	[InlineData(28, 127, "afa0454a4a572149b09a845baefef20384539a349933d15c281029ca")]
	[InlineData(28, 128, "f0ca1b2d7e6d603147b07d0560027876df36e2eeca2d7b3d59b47ee2")]
	[InlineData(28, 129, "b2638debd279de80b15faea232f3d25cb73ee0d709d664c57f281d98")]
	[InlineData(28, 255, "e47e3a0077ef4bee468428a6512d2212872613201c8d47e79642a70e")]
	[InlineData(28, 256, "36b87bde0ee2893d8f0e7fe59f60c6cb4a2d8aebdc8b1966380bfd57")]
	[InlineData(32, 0, "0e5751c026e543b2e8ab2eb06099daa1d1e5df47778f7787faab45cdf12fe3a8")]
	[InlineData(32, 1, "03170a2e7597b7b7e3d84c05391d139a62b157e78786d8c082f29dcf4c111314")]
	[InlineData(32, 3, "3d8c3d594928271f44aad7a04b177154806867bcf918e1549c0bc16f9da2b09b")]
	[InlineData(32, 127, "f2fe67ff342e21b8f45e8f2e0bcd1d9243245d50ee6c78042e9c491388791c72")]
	[InlineData(32, 128, "c3582f71ebb2be66fa5dd750f80baae97554f3b015663c8be377cfcb2488c1d1")]
	[InlineData(32, 129, "f7f3c46ba2564ff4c4c162da1f5b605f9f1c4aa6a20652a9f9a337c1a2f5b9c9")]
	[InlineData(32, 255, "1d0850ee9bca0abc9601e9deabe1418fedec2fb6ac4150bd5302d2430f9be943")]
	[InlineData(32, 256, "39a7eb9fedc19aabc83425c6755dd90e6f9d0c804964a1f4aaeea3b9fb599835")]
	public void ChrysalisDigestSizesMatchIndependentOracle(int digestBytes, int inputLength, string expected)
	{
		byte[] data = Enumerable.Range(0, inputLength).Select(i => (byte)i).ToArray();
		Assert.Equal(expected, Convert.ToHexString(Blake2b.HashData(digestBytes, data.AsSpan())).ToLowerInvariant());
	}

	// Public confirmed preprod bodies and fixture headers; Python hashlib verified ids/hashes.
	[Theory]
	[InlineData("header-00.cbor", "e5c46f069110d4f8d00a126fd06a783c0eb0a72fe4b9b60be3b3701b1d0b538b")]
	[InlineData("header-14.cbor", "22a529090ab5808cb10d26711a692370818bb81290c76dc4ebe916b97c528390")]
	[InlineData("header-29.cbor", "2ce35f9f072bcd0532f1e44c70cb83d9035e2c9bfa04048c4c8494ddecf780fd")]
	[InlineData("transfer-direct.body.cbor", "54439784ea11b89f3ce3b696e37699666bb30cefd870c1610998e9e8f65e895e")]
	[InlineData("transfer-ouroboros.body.cbor", "cdd34e23d6e866bcb60cdfd4d2ec195ec7755a2d10ab530de0391ba9620a062a")]
	[InlineData("transfer-kupmios-deposit.body.cbor", "5f3cbcc9cbcf620be453bb8da8c49dfcc00da12d64136c8ffb0ac3b072968fdb")]
	[InlineData("script-spend.body.cbor", "ac981dcdb75d942c0f9041af458d7d0d85983bc7cef6107387cab3c004bd61a1")]
	public void PublicCardanoBodyAndHeaderHash(string resource, string expected)
	{
		using Stream stream = typeof(ChrysalisHashDataTest).Assembly.GetManifestResourceStream("Blake.Test.Fixtures." + resource)
			?? throw new InvalidOperationException("Missing embedded fixture: " + resource);
		Assert.NotNull(stream);
		using var buffer = new MemoryStream();
		stream.CopyTo(buffer);
		Assert.Equal(expected, Convert.ToHexString(Blake2b.HashData(32, buffer.ToArray().AsSpan())).ToLowerInvariant());
	}


	// Published Cardano Foundation CIPs commit a4068a577790e7b17d2d6f00f6e54990cfcb7955.
	// CIP-0019/README.md: L95/L144 define BLAKE2b-224; L190/L191 publish keys;
	// L203/L215 publish payment enterprise addresses; L205/L217 publish stake addresses.
	// https://github.com/cardano-foundation/CIPs/blob/a4068a577790e7b17d2d6f00f6e54990cfcb7955/CIP-0019/README.md#L190-L217
	// Expected digests are decoded from these published addresses, not generated by hashlib.
	[Theory]
	[InlineData("addr_vk1w0l2sr2zgfm26ztc6nl9xy8ghsk5sh6ldwemlpmp9xylzy4dtf7st80zhd", "addr1vx2fxv2umyhttkxyxp8x0dlpdt3k6cwng5pxj3jhsydzers66hrl8")]
	[InlineData("addr_vk1w0l2sr2zgfm26ztc6nl9xy8ghsk5sh6ldwemlpmp9xylzy4dtf7st80zhd", "addr_test1vz2fxv2umyhttkxyxp8x0dlpdt3k6cwng5pxj3jhsydzerspjrlsz")]
	[InlineData("stake_vk1px4j0r2fk7ux5p23shz8f3y5y2qam7s954rgf3lg5merqcj6aetsft99wu", "stake1uyehkck0lajq8gr28t9uxnuvgcqrc6070x3k9r8048z8y5gh6ffgw")]
	[InlineData("stake_vk1px4j0r2fk7ux5p23shz8f3y5y2qam7s954rgf3lg5merqcj6aetsft99wu", "stake_test1uqehkck0lajq8gr28t9uxnuvgcqrc6070x3k9r8048z8y5gssrtvn")]
	public void PublishedCip19VerificationKeyHash224(string verificationKey, string publishedAddress)
	{
		byte[] key = decodeBech32(verificationKey);
		byte[] address = decodeBech32(publishedAddress);
		Assert.Equal(32, key.Length);
		Assert.Equal(29, address.Length);
		Assert.Equal(verificationKey.StartsWith("addr_vk1", StringComparison.Ordinal) ? 6 : 14, address[0] >> 4);
		Assert.Equal(address.AsSpan(1, 28).ToArray(), Blake2b.HashData(28, key.AsSpan()));
	}

	// Same primary CIPs commit, CIP-0188/README.md L234-L236:
	// published 529-byte artifact fingerprint and explicit BLAKE2b-224 template hash.
	// https://github.com/cardano-foundation/CIPs/blob/a4068a577790e7b17d2d6f00f6e54990cfcb7955/CIP-0188/README.md#L234-L236
	// Artifact: en7angled/toa commit 5f6bdaa1dc089ee85b0ac1691cbe959d6eca7c51, validators/ToaV1.uplc.
	[Fact]
	public void PublishedCip188TemplateHash224()
	{
		using Stream stream = typeof(ChrysalisHashDataTest).Assembly.GetManifestResourceStream("Blake.Test.Fixtures.cip188-ToaV1.uplc")
			?? throw new InvalidOperationException("Missing published CIP-188 artifact");
		using var buffer = new MemoryStream();
		stream.CopyTo(buffer);
		byte[] artifact = buffer.ToArray();
		Assert.Equal(529, artifact.Length);
		Assert.Equal("60e2e90cd3b48b3daab28a409b257cfa0554bd24b4c552b985df9aee654fbda0",
			Convert.ToHexString(Blake2b.HashData(32, artifact.AsSpan())).ToLowerInvariant());
		byte[] input = new byte[artifact.Length + 1];
		input[0] = 0x03;
		artifact.CopyTo(input, 1);
		Assert.Equal("b4e7310faacb77c9e5a68f325eb348a93d2025ecf472bc43007d5e1c",
			Convert.ToHexString(Blake2b.HashData(28, input.AsSpan())).ToLowerInvariant());
	}

	// Bech32 checksum and convertbits decoding of the published CIP-19 values.
	private static byte[] decodeBech32(string value)
	{
		const string alphabet = "qpzry9x8gf2tvdw0s3jn54khce6mua7l";
		int separator = value.LastIndexOf('1');
		Assert.InRange(separator, 1, value.Length - 7);
		uint checksum = 1;
		for (int i = 0; i < separator; i++) checksum = bech32Step(checksum) ^ (uint)(value[i] >> 5);
		checksum = bech32Step(checksum);
		for (int i = 0; i < separator; i++) checksum = bech32Step(checksum) ^ (uint)(value[i] & 31);
		uint accumulator = 0;
		int bits = 0;
		var bytes = new List<byte>();
		for (int i = separator + 1; i < value.Length; i++)
		{
			int digit = alphabet.IndexOf(value[i]);
			Assert.InRange(digit, 0, 31);
			checksum = bech32Step(checksum) ^ (uint)digit;
			if (i >= value.Length - 6) continue;
			accumulator = (accumulator << 5) | (uint)digit;
			bits += 5;
			if (bits >= 8)
			{
				bits -= 8;
				bytes.Add((byte)(accumulator >> bits));
			}
		}
		Assert.Equal(1u, checksum);
		Assert.InRange(bits, 0, 4);
		Assert.Equal(0u, accumulator & ((1u << bits) - 1));
		return bytes.ToArray();
	}

	private static uint bech32Step(uint checksum)
	{
		ReadOnlySpan<uint> generators = [ 0x3b6a57b2u, 0x26508e6du, 0x1ea119fau, 0x3d4233ddu, 0x2a1462b3u ];
		uint top = checksum >> 25;
		uint next = (checksum & 0x1ffffffu) << 5;
		for (int i = 0; i < generators.Length; i++)
			if (((top >> i) & 1) != 0) next ^= generators[i];
		return next;
	}

	[Fact]
	public void IntrinsicConfigurationIsRecordedAndHonored()
	{
		output.WriteLine($"AVX512F.VL={Avx512F.VL.IsSupported}; AVX2={Avx2.IsSupported}; SSE4.1={Sse41.IsSupported}; SSSE3={Ssse3.IsSupported}");
		// .NET 11 uses the family knob EnableAVX512; the old EnableAVX512F knob is ignored.
		if (Environment.GetEnvironmentVariable("DOTNET_EnableAVX512") == "0") Assert.False(Avx512F.IsSupported);
		if (Environment.GetEnvironmentVariable("DOTNET_EnableAVX2") == "0") Assert.False(Avx2.IsSupported);
		if (Environment.GetEnvironmentVariable("DOTNET_EnableHWIntrinsic") == "0") Assert.False(Sse2.IsSupported);
	}
}
