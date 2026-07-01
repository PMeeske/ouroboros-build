// <copyright file="MockEmbeddingModel.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Ouroboros.Tests.Mocks;

using Ouroboros.Domain;

/// <summary>
/// Mock embedding model for testing.
/// </summary>
public sealed class MockEmbeddingModel : IEmbeddingModel
{
    private readonly int _embeddingSize;

    /// <summary>
    /// Initializes a new instance of the <see cref="MockEmbeddingModel"/> class.
    /// </summary>
    /// <param name="embeddingSize">Size of embeddings to generate. Default: 384.</param>
    public MockEmbeddingModel(int embeddingSize = 384)
    {
        _embeddingSize = embeddingSize;
    }

    /// <inheritdoc/>
    public Task<float[]> CreateEmbeddingsAsync(string input, CancellationToken ct = default)
    {
        // Create deterministic embedding based on a stable input hash.
        // string.GetHashCode() is randomized per process and would make
        // embeddings differ between test runs.
        var hash = GetStableHash(input);
        var embedding = new float[_embeddingSize];
        var random = new Random(hash);

        for (int i = 0; i < _embeddingSize; i++)
        {
            embedding[i] = (float)(random.NextDouble() * 2.0 - 1.0); // Range: -1.0 to 1.0
        }

        // Normalize
        var norm = Math.Sqrt(embedding.Sum(x => x * x));
        if (norm > 0)
        {
            for (int i = 0; i < _embeddingSize; i++)
            {
                embedding[i] /= (float)norm;
            }
        }

        return Task.FromResult(embedding);
    }

    /// <summary>
    /// Computes a deterministic FNV-1a hash that is stable across processes and runs,
    /// unlike <see cref="string.GetHashCode()"/> which is randomized per process.
    /// </summary>
    /// <param name="input">The string to hash.</param>
    /// <returns>A stable 32-bit hash of the input.</returns>
    private static int GetStableHash(string input)
    {
        unchecked
        {
            const uint FnvOffsetBasis = 2166136261;
            const uint FnvPrime = 16777619;

            uint hash = FnvOffsetBasis;
            foreach (char c in input)
            {
                hash ^= c;
                hash *= FnvPrime;
            }

            return (int)hash;
        }
    }
}
