using UnityEngine;
using Fusion;
using Fusion.Addons.SimpleKCC;
using System;
using NUnit.Framework;
using System.Collections.Generic;

public class Player : NetworkBehaviour
{
    [Header("Player Values")]
    [SerializeField] private float playerSpeed;
    [SerializeField] private SimpleKCC kcc;
    [SerializeField] private MeshRenderer[] visualParts;
    [SerializeField] private float playerDamager = 20;
    [SerializeField] private float movementSyncThreshold = 0.1f;

    [Header("Camera Settings")]
    [SerializeField] private Transform camTransform;
    [SerializeField] private float mouseSensitivity = 0.15f;

    [Header("Attack Settings")]
    [SerializeField] private Transform AttackPoint;
    [SerializeField] private float AttackRange = 1f;
    [SerializeField] private LayerMask TargetLayer;

    

    // Netwoked variables
    [Networked] private NetworkButtons PreviousButtons { get; set; }
    [Networked] private Vector3 NetworkPosition { get; set; }
    [Networked] private NetworkString<_16> PlayerName { get; set; }
    
    private NetworkCharacterController cc;
    private Logger logger;
    private Vector3 lastMovedPos;


    public override void Spawned()
    {
         if(logger == null)
            logger = new Logger();
        
        kcc.SetGravity(Physics.gravity.y *2f);
        lastMovedPos = transform.position;
        NetworkPosition = transform.position;
       if (HasInputAuthority)
        {
            CameraFollow.Instance.SetTarget(camTransform);

            foreach(MeshRenderer renderer in visualParts)
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
        }
    
           
        if(logger == null)
            logger = new Logger();
       
    }
    private void Awake()
    {
    }

    public override void FixedUpdateNetwork()
    {
       
        if(GetInput(out NetworkInputData data))
        {
            // look dalta
            kcc.AddLookRotation(data.LookDelta * mouseSensitivity);
            UpdateCamTarget();
           
            // move and attack
            Vector3 worldDirection = kcc.TransformRotation * new Vector3(data.Direction.x, 0, data.Direction.y);
            if(data.Buttons.WasPressed(PreviousButtons, InputButtons.Attack))
            {
                logger.Log($"Attack Pressed{Runner.LocalPlayer.PlayerId}");
                DealDamage();
            }
            kcc.Move(worldDirection.normalized * playerSpeed);
            PreviousButtons = data.Buttons;

            // // Synce movement based on threshold
            float distance = Vector3.Distance(transform.position, lastMovedPos);

            if(distance > movementSyncThreshold)
            {
                NetworkPosition = transform.position;
                lastMovedPos = transform.position;
            }

            
        }
         else if (!HasInputAuthority)
        {
            transform.position = NetworkPosition;
        }
    }

    public override void Render()
    {
        if(HasInputAuthority)
            UpdateCamTarget();
    }

    private void UpdateCamTarget()
    {
        camTransform.localRotation = Quaternion.Euler(kcc.GetLookRotation().x, 0f, 0f);
    }

    private void DealDamage()
    {
        if(!HasInputAuthority) return;
        
        if(AttackPoint == null)
            return;

        Collider[] hits = Physics.OverlapSphere(AttackPoint.position, AttackRange, TargetLayer);
        HashSet<GameObject> damagedObjects = new HashSet<GameObject>(); 
    
        foreach (Collider hit in hits)
        {
            if(transform.root == hit.transform.root)
                continue;

            GameObject targetGameObject = hit.transform.root.gameObject;

            if(damagedObjects.Contains(targetGameObject))
                continue;
            
            HealthComponent hitTargetHealth = targetGameObject.GetComponent<HealthComponent>();

            if(hitTargetHealth != null)
            {
                if(hitTargetHealth.IsDead) continue;
                damagedObjects.Add(targetGameObject);
                hitTargetHealth.RequestTakeDamage(playerDamager);
                logger.Log($"Dealing damage to {targetGameObject.name}");
                
            }
        }
    }

    public string GetPlayerName()
    {
        return PlayerName.ToString();
    }
    public void SetPlayerName(string name)
    {
        PlayerName = name;
    }
}
