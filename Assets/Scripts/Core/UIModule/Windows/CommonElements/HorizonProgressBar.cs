using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace UApp.Core.UI.Components
{
    /// <summary>
    /// Base serializable wrapper for specific progressbars
    /// </summary>
    public abstract class HorizonProgressBar : MonoBehaviour
    {
        public abstract float FillAmount { get; set; }
        public void SetFillAmount(float value) { FillAmount = value; }
    }
}
