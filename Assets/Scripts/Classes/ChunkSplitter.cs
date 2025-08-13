using System;
using System.Collections.Generic;
using System.Linq;
using Thor.Core;
using Random = UnityEngine.Random;

namespace Mod_90081064e44148eb97599dd0fa01bd85
{
    [Serializable]
    public struct GoldChunk
    {
        public int Size;

        public AssetReference<ItemData> Data;

        public GoldChunk(int size, AssetReference<ItemData> data)
        {
            Size = size;
            Data = data;
        }
    }
    
    public static class ChunkSplitter
    {
        public static List<int> DivideIntoWeightedChunks(int totalNumber, int[] chunkSizes, List<int> weights)
        {
            var chunks = new List<int>();
            var remainingNumber = totalNumber;

            while (remainingNumber > 0)
            {
                // Determine possible chunks and their corresponding weights
                var possibleChunks = new List<int>();
                var possibleWeights = new List<int>();

                for (int i = 0; i < chunkSizes.Length; i++)
                {
                    if (chunkSizes[i] <= remainingNumber)
                    {
                        possibleChunks.Add(chunkSizes[i]);
                        possibleWeights.Add(weights[i]);
                    }
                }

                if (possibleChunks.Count > 0)
                {
                    // Perform a weighted random selection
                    int chosenChunk = GetWeightedRandomChunk(possibleChunks, possibleWeights);
                    chunks.Add(chosenChunk);
                    remainingNumber -= chosenChunk;
                }
                else
                {
                    // This block should not be reached if the input number is valid
                    break;
                }
            }

            return chunks;
        }

        /// <summary>
        /// Selects a random item from a list based on weights.
        /// </summary>
        /// <param name="chunks">The list of possible chunk sizes.</param>
        /// <param name="weights">The corresponding list of weights.</param>
        /// <returns>A randomly selected chunk based on its weight.</returns>
        private static int GetWeightedRandomChunk(List<int> chunks, List<int> weights)
        {
            int totalWeight = weights.Sum();
            int randomNumber = Random.Range(0, totalWeight);;

            for (int i = 0; i < chunks.Count; i++)
            {
                if (randomNumber < weights[i])
                {
                    return chunks[i];
                }
                randomNumber -= weights[i];
            }

            // Fallback, should not be reached with valid weights
            return chunks.Last();
        }
    }
}