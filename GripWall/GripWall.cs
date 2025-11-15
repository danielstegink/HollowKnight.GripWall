using System.Collections.Generic;
using System.Diagnostics;
using HKMirror.Reflection.SingletonClasses;
using Modding;
using UnityEngine;

namespace GripWall
{
    public class GripWall : Mod
    {
        internal static GripWall Instance;

        public override string GetVersion() => "1.0.1.1";

        public override void Initialize(Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
        {
            Log("Initializing");

            Instance = this;
            On.HeroController.Update += PauseWhileClimbing;
            On.HeroController.RegainControl += OnRegainControl;

            Log("Initialized");
        }

        /// <summary>
        /// Timer for ensuring delay in antigravity
        /// </summary>
        private Stopwatch timer = Stopwatch.StartNew();

        /// <summary>
        /// Stops (or at least slows down) the player while clinging to a wall
        /// </summary>
        /// <param name="orig"></param>
        /// <param name="self"></param>
        private void PauseWhileClimbing(On.HeroController.orig_Update orig, HeroController self)
        {
            orig(self);

            if (self.cState.wallSliding)
            {
                if (AffectedByGravity() && 
                    timer.ElapsedMilliseconds > 100)
                {
                    self.AffectedByGravity(false);
                    //Log($"Wall sliding. Gravity disabled.");
                }
            }
            else if (self.cState.falling ||
                        self.cState.jumping ||
                        self.cState.doubleJumping ||
                        self.cState.wallJumping ||
                        (self.cState.touchingWall && // Want to resume gravity after a CDash, but not during
                            !self.cState.superDashOnWall))
            {
                if (!AffectedByGravity() &&
                    !self.cState.superDashing)
                {
                    self.AffectedByGravity(true);
                    //Log($"Airborne. Gravity enabled.");
                }
            }
        }

        /// <summary>
        /// There is a potential bug with CDash where we try to CDash, can't because we're too high on the wall.
        /// Then we're kinda stuck there cuz charging CDash kills all gravity. 
        /// So when we regain control, we will trigger a timer preventing gravity from being disabled right away.
        /// </summary>
        /// <param name="orig"></param>
        /// <param name="self"></param>
        private void OnRegainControl(On.HeroController.orig_RegainControl orig, HeroController self)
        {
            orig(self);
            timer = Stopwatch.StartNew();

            //Log($"Control regained. Affected by gravity: {AffectedByGravity()}");
        }

        /// <summary>
        /// Checks if the player is currently affected by gravity
        /// </summary>
        /// <returns></returns>
        private bool AffectedByGravity()
        {
            return HeroControllerR.rb2d.gravityScale > 0;
        }
    }
}