// Created By   :   Isaac Bustad
// Created      :   11/02/2026

using UnityEngine;
using FishNet.Object;
using FishNet.Connection;

namespace BugFreeProductions.Networking
{
    [RequireComponent(typeof(Rigidbody))]
    public class NetworkPhysicsOwnershipManager : NetworkBehaviour
    {
        #region Vars
        private Rigidbody rb;
        #endregion Vars

        #region Unity Methods
        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }
        #endregion Unity Methods

        #region FishNet Overrides
        public override void OnStartClient()
        {
            base.OnStartClient();          
            UpdatePhysicsState();
        }

        public override void OnStartServer()
        {
            base.OnStartServer();
            UpdatePhysicsState();
        }

        // Called on the server when object ownership changes
        public override void OnOwnershipServer(NetworkConnection prevOwner)
        {
            base.OnOwnershipServer(prevOwner);
            UpdatePhysicsState();
        }

        // Called on the client when object ownership changes
        public override void OnOwnershipClient(NetworkConnection prevOwner)
        {
            base.OnOwnershipClient(prevOwner);
            UpdatePhysicsState();
        }
        #endregion FishNet Overrides

        #region Physics State Management
        private void UpdatePhysicsState()
        {

            // Pure clients only run local physics if they own the object; non-owners stay kinematic.
            bool simulateLocally = base.IsOwner;
            rb.isKinematic = !simulateLocally;
            rb.useGravity = simulateLocally;

        }
        #endregion Physics State Management
    }
}