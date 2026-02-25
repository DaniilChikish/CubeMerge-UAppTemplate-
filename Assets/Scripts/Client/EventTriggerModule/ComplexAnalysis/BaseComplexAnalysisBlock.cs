using UApp.Client.Controllers.Triggers.CSA.Interfaces;
using UApp.Core.Main.Interfaces;
using UApp.Core.Main.Signals;
using System.Collections.Generic;
using UniRx;

namespace UApp.Client.Controllers.Triggers.CSA
{
    public abstract class BaseComplexAnalysisBlock : IComplexAnalysisBlock
    {
        protected IGameManager gameManager;
        protected ComplexAnalysisManager complexAnalysisManager;
        protected int id;
        protected ComplexAnalysisBlockScheme scheme;

        public BaseComplexAnalysisBlock(IGameManager gameManager)
        {
            this.gameManager = gameManager;
        }
        public virtual void Initialize(ComplexAnalysisManager complexAnalysisManager, int id, ComplexAnalysisBlockScheme scheme)
        {
            this.complexAnalysisManager = complexAnalysisManager;
            this.id = id;
            this.scheme = scheme;
        }

        public abstract void Run();
        protected void FireTriggered()
        {
            MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.CSA_Triggered).Add(EventParams.ID, id));
        }
        protected void FireTriggered(List<KeyValuePair<EventParams, object>> @params)
        {
            MessageBroker.Default.Publish(new GameEventSignal(BaseGameEvents.CSA_Triggered).Add(EventParams.ID, id).AddParams(@params));
        }

        protected void DeactivateSelf()
        {
            complexAnalysisManager.DeactivateBlock(id, scheme.PermanentDeactivation);
            Dispose();
        }
        protected abstract void Dispose();
    }
}
