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
            // 1. The server is always authoritative and must simulate physics.
            if (base.IsServerInitialized)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                return;
            }

            // Pure clients only run local physics if they own the object; non-owners stay kinematic.
            bool simulateLocally = base.IsOwner;
            rb.isKinematic = !simulateLocally;
            rb.useGravity = simulateLocally;
        }
        #endregion Physics State Management
    }
}


/*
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
            if(base.IsHostInitialized) return;        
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
            if(IsHostInitialized) return;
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
*/