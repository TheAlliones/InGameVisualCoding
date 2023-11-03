using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_Branch : Expression
    {

        public vsb_Branch() { 
            
        }

        protected override IEnumerator executeDelayed()
        {
            bool b = Boolean.fromData(GetData(0)).getValue();
            if (b)
            {
                yield return Utils.monoBehaviour.StartCoroutine(ExecuteFollowingDelay(1,false));
            }
            else
            {
                yield return Utils.monoBehaviour.StartCoroutine(ExecuteFollowingDelay(2, false));
            }
            ExecuteFollowing(0);
        }


    }
}