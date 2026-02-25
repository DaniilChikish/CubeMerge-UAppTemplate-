using System;
using System.Collections.Generic;
using Core.MainModule.Interfaces;
using UApp.Core.Main.Interfaces;
using UApp.Core.UI.Components.Statemachine;
using UnityEngine;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Компонент смены булевого состояния (тумблер), а так же для множеств IStateable<bool>, реализовывая интерфейс IToggleableRepositoryController
    /// </summary>
    public class ToggleableComponent : MonoBehaviour, IToggleableRepositoryController
    {
        [SerializeField] private bool _isTurnState;

        public event Action<bool> OnStateChange;

        private IRepositoryController<ISetState<bool>> _currentRepository;

        [SerializeField] private ChangeStatesImplementation<bool> changeStatesBehaviour;

        private void Awake()
        {
            CheckReinit();
        }

        private void InitSelf()
        {
            var newRepository = new BaseRepositoryControllerList<ISetState<bool>>();
            Init(newRepository);
        }

        private void CheckReinit()
        {
            if (_currentRepository == null)
                InitSelf();
        }

        public void Init(IRepositoryController<ISetState<bool>> currentRepository)
        {
            FuncBeforeInitRepository(currentRepository);
            _currentRepository = currentRepository;
            SetState(_isTurnState, true);
        }

        public void RevertState()
        {
            SetState(!GetState());
        }

        public bool GetState()
        {
            return _isTurnState;
        }

        public void SetState(bool setState, bool isForcibly = false)
        {
            if(!isForcibly)
                if (GetState() == setState)
                    return;

            _isTurnState = setState;
            _currentRepository?.ExecuteForAll(x => x.SetState(setState));
            OnStateChange?.Invoke(_isTurnState);
            FuncAfterChangeState(_isTurnState);
        }

        public void AddItem(ISetState<bool> item)
        {
            CheckReinit();
            _currentRepository.AddItem(item);
        }

        public void AddRange(IList<ISetState<bool>> items)
        {
            CheckReinit();
            _currentRepository.AddRange(items);
        }

        protected virtual void FuncAfterChangeState(bool setState)
        {
            changeStatesBehaviour.SetState(setState);
        }

        protected virtual void FuncBeforeInitRepository(IRepositoryController<ISetState<bool>> currentRepository)
        {

        }
    }
}