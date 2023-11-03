using UnityEngine;
using System.Collections;

namespace VisualScripting
{
    public class vsb_While_Loop : Expression
    {
        public static int maxInterations = 1000;

        protected override void execute()
        {
            int it = 0;
            while (Boolean.fromData(GetData(0)).getValue() && it < maxInterations)
            {
                ExecuteFollowing(1);
                it++;
            }
        }
    }
}