L'attribut `[System.Serializable]` permet à Unity de **sauvegarder les données d'une classe personnalisée et de les afficher dans l'Inspector**, même si cette classe n'hérite pas de `MonoBehaviour`.

C'est un mécanisme important dans Unity, car il permet de séparer les données de la logique du programme.

## **1. Le problème sans&#x20;**`[System.Serializable]`

Imaginons que tu possèdes la classe suivante :

```
public class VehicleConfig
{
    public float maxSpeed = 20f;
    public float acceleration = 2f;
}
```

Et que tu l'utilises dans un `MonoBehaviour` :

```
public class VehicleSimulator : MonoBehaviour
{
    public VehicleConfig config = new VehicleConfig();
}
```

Dans Unity, tu pourrais t'attendre à voir les paramètres `maxSpeed` et `acceleration` directement dans l'Inspector.

Mais ce n'est pas le cas : Unity ne sérialise pas automatiquement les instances de classes personnalisées qui ne sont pas marquées comme sérialisables.

## **2. La solution :&#x20;**`[System.Serializable]`

On ajoute l'attribut devant la déclaration de la classe :

```
[System.Serializable]
public class VehicleConfig
{
    public float maxSpeed = 20f;
    public float acceleration = 2f;
}
```

Désormais, Unity peut :

1. Lire les champs sérialisables de la classe.
2. Afficher leurs valeurs dans l'Inspector.
3. Enregistrer leurs valeurs dans les données de la scène ou du prefab.
4. Restaurer ces valeurs lorsque la scène ou le prefab est chargé.

[Unity - Manual: Create a custom Inspector](https://images.openai.com/static-rsc-4/cOGH6X1FKlfI77FijVwQkk2p4_yOof5_b1xrf0MdrIiS5tEv1PFjAicC-t2MZx_UbSqGmwc25Iy8r3PWzXOT3IJlvrKuGZPNqTVzKO0Ce7LfI08LKupVFwzVJG8hX7SZsnuda8EG5Wc1RBhpFNGuNjube-SB3_rWQWUOzBSgjCk?purpose=inline)

[docs.unity3d.com](https://docs.unity3d.com/6000.1/Documentation/Manual/UIE-HowTo-CreateCustomInspector.html?utm_source=chatgpt.com)

## **3. Qu'est-ce que la sérialisation exactement ?**

La sérialisation est un mécanisme informatique qui consiste à **transformer les données d'un objet en une représentation que l'on peut stocker ou transmettre**, puis à reconstruire cet objet à partir de cette représentation.

Par exemple, considérons cet objet :

```
VehicleConfig config = new VehicleConfig();

config.maxSpeed = 25f;
config.acceleration = 3f;
```

Sa représentation sérialisée pourrait conceptuellement ressembler à ceci :

```
{
    "maxSpeed": 25.0,
    "acceleration": 3.0
}
```

Attention : Unity n'utilise pas nécessairement du JSON pour enregistrer ces données. Il possède son propre système de sérialisation.

Lors du chargement, Unity restaure les valeurs de l'objet.

## **4. Quelles données Unity peut-il sérialiser ?**

L'attribut `[System.Serializable]` ne signifie pas que tous les éléments d'une classe seront automatiquement sauvegardés.

Unity applique plusieurs règles :

| Élément                          | Sérialisé par Unity ?             |
| -------------------------------- | --------------------------------- |
| `public float speed`             | Oui                               |
| `private float speed`            | Non, sauf avec `[SerializeField]` |
| `public string name`             | Oui                               |
| `public List<float> values`      | Oui                               |
| `public Dictionary<string, int>` | Non, pas directement              |
| `public static float speed`      | Non                               |
| `public const float speed`       | Non                               |

Par exemple, tu peux aussi écrire :

```
[System.Serializable]
public class VehicleConfig
{
    [SerializeField]
    private float maxSpeed = 20f;

    public float MaxSpeed => maxSpeed;
}
```

Ici :

- `[SerializeField]` demande à Unity de sérialiser le champ privé.
- `private` empêche les autres classes de modifier directement ce champ.
- `MaxSpeed` est une propriété en lecture seule qui permet aux autres classes de récupérer sa valeur.

C'est une approche intéressante pour mieux contrôler l'accès aux paramètres.

## **5. Pourquoi est-ce utile dans ton simulateur ?**

L'intérêt architectural est de pouvoir configurer plusieurs véhicules sans modifier le code de simulation.

Par exemple :

**VehicleSimulator**

Composant attaché à un GameObject Unity

**VehicleConfig**

Max speed

**20 m/s**

Acceleration

**2 m/s²**

Deceleration

**4 m/s²**

**VehicleSimulator logic**

Utilise les paramètres de `VehicleConfig` pour calculer l'évolution de `VehicleState`.

Tu pourrais ainsi créer :

- Un véhicule A avec une vitesse maximale de 20 m/s.
- Un véhicule B avec une vitesse maximale de 40 m/s.
- Un véhicule C avec une accélération différente.

Le même moteur de simulation pourrait gérer les trois véhicules.

## **6. Une distinction importante :&#x20;**`[System.Serializable]`**&#x20;et&#x20;**`MonoBehaviour`

Ces deux mécanismes ont des rôles différents :

| `[System.Serializable]`                                         | `MonoBehaviour`                                                    |
| --------------------------------------------------------------- | ------------------------------------------------------------------ |
| Permet la sérialisation d'une classe personnalisée.             | Permet à une classe de devenir un composant Unity.                 |
| Ne permet pas d'attacher directement la classe à un GameObject. | Permet d'attacher le composant à un GameObject.                    |
| Ne donne pas accès aux événements Unity comme `Update()`.       | Donne accès au cycle de vie Unity (`Awake`, `Start`, `Update`...). |

**À retenir :** `[System.Serializable]` indique à Unity comment sauvegarder les données d'une classe. Il ne transforme pas cette classe en composant Unity et ne lui donne pas de comportement particulier à l'exécution.