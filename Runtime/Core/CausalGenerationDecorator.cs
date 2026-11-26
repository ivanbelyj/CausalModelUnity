using UnityEngine;
using CausalModel.Fixation;
using CausalModel.Model.Instance;
using CausalModel.Fixation.Fixators;
using CausalModel.Blocks;
using System;
using CausalModel.Running.FixationRunning;
using CausalModel.Running.Models.FixationResult;

public class CausalGenerationDecorator<TFactValue>
    where TFactValue : class
{
    private readonly CausalGenerationConfig<TFactValue> causalGenerationConfig;
    private readonly Func<IFixator<TFactValue>> createFixator;
    private readonly FixationFacadeBuilder<TFactValue> fixationFacadeBuilder;

    [SerializeField]
    private bool showLogMessages = true;

    private FixationFacade<TFactValue> fixationFacade;
    private CausalGenerator<TFactValue> generator;
    private int? seed;
    private bool isReset;

    private string mainCausalModelName;

    public bool ShowLogMessages => showLogMessages;

    public CausalGenerationDecorator(
        CausalGenerationConfig<TFactValue> causalGenerationConfig,
        Func<IFixator<TFactValue>> createFixator = null,
        Action<FixationFacadeBuilder<TFactValue>> configureBuilder = null)
    {
        this.causalGenerationConfig = causalGenerationConfig;
        this.createFixator = createFixator;
        fixationFacadeBuilder = CreateFixationFacadeBuilder();
        configureBuilder?.Invoke(fixationFacadeBuilder);
    }

    // public IEnumerable<InstanceFact<TFactValue>> GetAbstractFactVariantsByVariant(InstanceFactId factId)
    // {
    //     var abstractFactId = generator.GetAbstractFact(generator.ModelProvider.GetFact(factId));
    //     return generator.GetAbstractFactVariants(abstractFactId.InstanceFactId);
    // }

    public void Reset(int? seed = null)
    {
        fixationFacade = fixationFacadeBuilder.Build();
        this.seed = seed;

        isReset = true;
    }

    public void SetModel(string mainCausalModelName)
    {
        this.mainCausalModelName = mainCausalModelName;
    }

    public void Fixate()
    {
        EnsureInitialized();

        // This method requires manually created generator.
        // Create when Fixate is called the first time after Reset
        if (isReset)
        {
            generator = fixationFacade.CreateGenerator(
                GetSeed(),
                mainCausalModelName ?? causalGenerationConfig.DefaultModelName);
        }
        generator.FixateRootFacts();

        // Should be reset to generate other causal entities
        // (for example, when we generate many characters using single
        // CausalGenerationDecorator)
        isReset = false;
    }

    public FixationResult<TFactValue> RunFixation()
    {
        EnsureInitialized();
        var fixationRunner = new FixationRunner<TFactValue>(fixationFacade);
        return fixationRunner.Run(GetSeed());
    }

    protected virtual FixationFacadeBuilder<TFactValue> CreateFixationFacadeBuilder()
    {
        var builder = new FixationFacadeBuilder<TFactValue>(causalGenerationConfig.CausalBundle);
        builder.UseFixatorFactory(createFixator);

        if (showLogMessages)
        {
            AddLogMessages(builder);
        }

        return builder;
    }

    private int? GetSeed() => seed ?? causalGenerationConfig.DefaultSeed;

    private void EnsureInitialized()
    {
        if (fixationFacadeBuilder == null)
        {
            Reset();
        }
    }

    #region Logging
    private FixationFacadeBuilder<TFactValue> AddLogMessages(
        FixationFacadeBuilder<TFactValue> builder)
    {
        builder
            .AddOnFactFixated((sender, fact, fixationData) =>
            {
                LogFactFixated(fact, fixationData);
            })
            .AddOnBlockImplemented((sender, block, convention, implementation) =>
            {
                LogBlockImplemented(block);
            })
            .AddOnModelInstanceCreated((sender, modelInstance) =>
            {
                LogModelInstanceCreated(modelInstance);
            });

        return builder;
    }

    private void LogBlockImplemented(DeclaredBlock block)
    {
        Debug.Log($"Block implemented: {block.Id}");
    }

    private void LogModelInstanceCreated(ModelInstance<TFactValue> modelInstance)
    {
        Debug.Log($"Model instantiated: {modelInstance.Model.Name} " +
            $"{modelInstance.InstanceId}");
    }

    private static void LogFactFixated(
        InstanceFact<TFactValue> fixatedFact,
        FixationData fixationData)
    {
        if (fixationData.IsOccurred)
        {
            Debug.Log(
                "Fixated: "
                + (fixatedFact.Fact.IsRootCause() ? "" : "\t")
                + fixatedFact.Fact.FactValue + $" ({fixatedFact.InstanceFactId})");
        }
    }
    #endregion
}
