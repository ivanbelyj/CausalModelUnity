using CausalModel.Common;
using UnityEngine;

[System.Serializable]
public record CausalGenerationConfig<TFactValue>
    where TFactValue : class
{
    [SerializeField]
    private CausalBundleAsset bundleAsset;

    [SerializeField]
    [Tooltip(
        "The name of the default model used in generation. Ensure it exists in the causal " +
        "bundle. Leave empty to use default main model configured in the causal bundle.")]
    private string defaultModelName = "";

    [SerializeField]
    [Tooltip("Generation seed, ensuring reproducibility. Set -1 to use random")]
    private int defaultSeed = -1;

    public CausalBundle<TFactValue> CausalBundle => bundleAsset.GetCausalBundle<TFactValue>();
    public string DefaultModelName
    {
        get
        {
            if (string.IsNullOrWhiteSpace(defaultModelName))
            {
                return null;
            }
            return defaultModelName;
        }
    }
    
    public int? DefaultSeed
    {
        get
        {
            return defaultSeed == -1 ? null : defaultSeed;
        }
    }
}
