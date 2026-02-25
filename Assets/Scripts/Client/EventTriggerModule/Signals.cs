using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace UApp.Client.Controllers.Triggers.Signals
{
    /// <summary>
    /// Сигнал исполнения состояния (ACTIVATE, OPEN, CLOSE) триггера. 
    /// Триггер посылает сигнал, игровые сущности (менеджер квестов, диалогов, команд и прочего) ловит сигнал
    /// и обрабатывает соотвествующим образом, например, запускает квест, открывает диалог и т.д.
    /// </summary>
    public class InvokeTriggerSignal
    {
        public List<TriggerPayload> Entities;
    }

    public class SetupTriggerLayerSignal
    {
        public int Layer;

        public SetupTriggerLayerSignal(int value)
        {
            Layer = value;
        }
    }
}
