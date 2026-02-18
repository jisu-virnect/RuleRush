using UnityEngine;
using Zenject;

namespace RuleRush
{
    public class GameInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            // Services
            Container.Bind<IRuleService>().To<RuleService>().AsSingle();
            Container.Bind<IScoreService>().To<ScoreService>().AsSingle();
            Container.Bind<IGameFlowService>().To<GameFlowService>().AsSingle();
            
            // ViewModels
            Container.BindInterfacesTo<GameViewModel>().AsSingle();
        }
    }
}