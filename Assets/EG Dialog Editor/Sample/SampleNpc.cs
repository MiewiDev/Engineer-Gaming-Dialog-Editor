using EG.Dialog.Runtime;
using UnityEngine;

namespace EG.Dialog.Samples
{
    public class SampleNpc : BaseNpc
    {
        private void Start()
        {
            StartDialog();
        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            { Advance(); }

            if (Input.GetKeyDown(KeyCode.Alpha1))
            { Advance(0); }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            { Advance(1); }
        }

        public override void EndDialog()
        {
            Debug.Log("Dialog Ended");
            base.EndDialog();
        }
    }
}
