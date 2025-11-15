using System;
using System.Collections.Generic;
using HKMirror.Reflection.SingletonClasses;
using Modding;
using Newtonsoft.Json;
using UnityEngine;

namespace GripWall
{
    public class GripWall : Mod
    {
        internal static GripWall Instance;

        public override string GetVersion() => "1.0.1.0";

        public override void Initialize(Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
        {
            Log("Initializing");

            Instance = this;
            On.HeroController.Update += PauseWhileClimbing;
            On.HeroController.RegainControl += OnRegainControl;

            Log("Initialized");
        }

        private void OnRegainControl(On.HeroController.orig_RegainControl orig, HeroController self)
        {
            //Log("Regaining control");
            orig(self);

            //Log($"Control regained. Affected by gravity: {AffectedByGravity()}");
        }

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
                //Log("Wall sliding");
                if (AffectedByGravity())
                {
                    self.AffectedByGravity(false);
                }
            }
            else if (self.cState.falling ||
                        self.cState.jumping ||
                        self.cState.doubleJumping ||
                        self.cState.wallJumping ||
                        (self.cState.touchingWall && // Want to resume gravity after a CDash, but not during
                            !self.cState.superDashOnWall))
            {
                //Log("Airborne");
                if (!AffectedByGravity() &&
                    !self.cState.superDashing)
                {
                    self.AffectedByGravity(true);
                }
            }
            else if (self.cState.isPaused)
            {
                //Log($"Paused. Affected by gravity: {AffectedByGravity()}");
            }
            else
            {
                //Log(JsonConvert.SerializeObject(self.cState));
            }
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