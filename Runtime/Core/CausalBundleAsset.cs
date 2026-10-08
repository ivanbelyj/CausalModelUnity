using System.Text.RegularExpressions;
using CausalModel.Common;
using CausalModel.Serialization;
using UnityEngine;

[CreateAssetMenu(
    fileName = "New Causal Bundle asset",
    menuName = "Causal Bundle/Causal Bundle asset",
    order = 52)]
public class CausalBundleAsset : ScriptableObject
{
    [SerializeField]
    private TextAsset causalBundleTextAsset;

    private object causalBundle;

    public CausalBundle<TFactValue> GetCausalBundle<TFactValue>()
        where TFactValue : class
    {
        // TODO: Нужно поменять десериализацию
        // https://chat.qwen.ai/c/ae54951a-b022-4569-b30b-2e68573351f2
        causalBundle ??= SerializationUtils.FromJson<TFactValue>(causalBundleTextAsset.text);
        return (CausalBundle<TFactValue>)causalBundle;
    }
}
