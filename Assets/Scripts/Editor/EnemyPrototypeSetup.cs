using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

// Run explicitly from the menu; this does not change the open scene.
public static class EnemyPrototypeSetup
{
    private const string Folder = "Assets/EnemyPrototype";

    [MenuItem("Tools/Enemy Prototype/Create Starter Assets")]
    public static void CreateStarterAssets()
    {
        if (AssetDatabase.IsValidFolder(Folder))
        {
            return;
        }
        AssetDatabase.CreateFolder("Assets", "EnemyPrototype");
        BehaviourTree tree = ScriptableObject.CreateInstance<BehaviourTree>();
        AssetDatabase.CreateAsset(tree, Folder + "/EnemyBehaviour.asset");
        var root = (RootNode)tree.CreateNode(typeof(RootNode));
        var selector = (SwitchNode)tree.CreateNode(typeof(SwitchNode));
        var position = (EnemyPositionNode)tree.CreateNode(typeof(EnemyPositionNode));
        var sequence = (SequenceNode)tree.CreateNode(typeof(SequenceNode));
        var canAttack = (EnemyCanAttackNode)tree.CreateNode(typeof(EnemyCanAttackNode));
        var attackNode = (EnemyAttackNode)tree.CreateNode(typeof(EnemyAttackNode));
        root.Position = new Vector2(300, 0);
        selector.Position = new Vector2(300, 150);
        position.Position = new Vector2(80, 320);
        sequence.Position = new Vector2(400, 320);
        canAttack.Position = new Vector2(300, 490);
        attackNode.Position = new Vector2(500, 490);
        tree.RootNode = root;
        tree.AddChild(root, selector);
        tree.AddChild(selector, position);
        tree.AddChild(selector, sequence);
        tree.AddChild(sequence, canAttack);
        tree.AddChild(sequence, attackNode);
        EditorUtility.SetDirty(tree);
        AssetDatabase.SaveAssets();

        GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectile.name = "EnemyProjectile";
        projectile.transform.localScale = Vector3.one * 0.3f;
        Object.DestroyImmediate(projectile.GetComponent<Collider>());
        projectile.AddComponent<EnemyProjectile>();
        GameObject projectilePrefab = PrefabUtility.SaveAsPrefabAsset(projectile, Folder + "/EnemyProjectile.prefab");
        Object.DestroyImmediate(projectile);

        CreateEnemy("MeleeEnemy", tree, null, false);
        CreateEnemy("RangedEnemy", tree, projectilePrefab.GetComponent<EnemyProjectile>(), true);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void CreateEnemy(string name, BehaviourTree tree, EnemyProjectile projectile, bool ranged)
    {
        GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemy.name = name;
        enemy.AddComponent<Health>();
        NavMeshAgent agent = enemy.AddComponent<NavMeshAgent>();
        agent.speed = ranged ? 5f : 7f;
        agent.stoppingDistance = ranged ? 0.3f : 1.2f;
        EnemyMovement movement = enemy.AddComponent<EnemyMovement>();
        EnemyAttack attack = enemy.AddComponent<EnemyAttack>();
        EnemyBrain brain = enemy.AddComponent<EnemyBrain>();
        AiAgent ai = enemy.AddComponent<AiAgent>();

        GameObject indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        indicator.name = "AttackWindUpIndicator";
        indicator.transform.SetParent(enemy.transform, false);
        indicator.transform.localPosition = new Vector3(0f, 1.3f, 0f);
        indicator.transform.localScale = Vector3.one * 0.3f;
        Object.DestroyImmediate(indicator.GetComponent<Collider>());
        indicator.SetActive(false);

        SerializedObject attackSettings = new SerializedObject(attack);
        attackSettings.FindProperty("attackType").enumValueIndex = ranged ? 1 : 0;
        attackSettings.FindProperty("attackRange").floatValue = ranged ? 35f : 2.2f;
        attackSettings.FindProperty("projectilePrefab").objectReferenceValue = projectile;
        attackSettings.FindProperty("windUpIndicator").objectReferenceValue = indicator;
        attackSettings.ApplyModifiedPropertiesWithoutUndo();
        SerializedObject brainSettings = new SerializedObject(brain);
        brainSettings.FindProperty("movement").objectReferenceValue = movement;
        brainSettings.FindProperty("attack").objectReferenceValue = attack;
        brainSettings.FindProperty("health").objectReferenceValue = enemy.GetComponent<Health>();
        brainSettings.ApplyModifiedPropertiesWithoutUndo();
        SerializedObject aiSettings = new SerializedObject(ai);
        aiSettings.FindProperty("behaviourTree").objectReferenceValue = tree;
        aiSettings.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.SaveAsPrefabAsset(enemy, Folder + "/" + name + ".prefab");
        Object.DestroyImmediate(enemy);
    }
}
