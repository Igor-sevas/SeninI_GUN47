using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DefaultNamespace
{
    public class PositionSaver : MonoBehaviour
    {
        [Serializable]
        public struct Data
        {
            public Vector3 Position;
            public float Time;
        }
        [SerializeField, ReadOnly, Tooltip("To fill in this field, you need to use the context menu in the inspector and the \"Create File\" command.")]
        private TextAsset _json;

        [field: SerializeField, HideInInspector]

        public List<Data> Records { get; private set; } 

        private void Awake()
        {
            //todo comment: Что будет, если в теле этого условия не сделать выход из метода?
            //Ответ: Если не сделать выход из метода, то последующий код будет выполняться, несмотря на отсутствие необходимого TextAsset,
            // что может привести к ошибкам или некорректному поведению.
            if (_json == null)
            {
                gameObject.SetActive(false);
                Debug.LogError("Please, create TextAsset and add in field _json");
                return;
            }

            JsonUtility.FromJsonOverwrite(_json.text, this);
            //todo comment: Для чего нужна эта проверка (что она позволяет избежать)?
            // Ответ: Эта проверка позволяет избежать ошибок, если список записей не был инициализирован.
            if (Records == null)
                Records = new List<Data>();
        }

        private void OnDrawGizmos()
        {
            //todo comment: Зачем нужны эти проверки (что они позволляют избежать)?
            //Ответ: Эти проверки позволяют избежать ошибок при попытке доступа к пустому или неинициализированному списку записей, что может привести к исключениям.
            if (Records == null || Records.Count == 0) return;
            var data = Records;
            var prev = data[0].Position;
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(prev, 0.3f);
            //todo comment: Почему итерация начинается не с нулевого элемента?
            //Ответ: Итерация начинается с первого элемента, потому что нулевой элемент уже был использован для установки начальной позиции.
            for (int i = 1; i < data.Count; i++)
            {
                var curr = data[i].Position;
                Gizmos.DrawWireSphere(curr, 0.3f);
                Gizmos.DrawLine(prev, curr);
                prev = curr;
            }
        }

#if UNITY_EDITOR
        [ContextMenu("Create File")]
        private void CreateFile()
        {
            //todo comment: Что происходит в этой строке?
            //Ответ: В этой строке создается новый файл "Path.txt" в папке Assets проекта Unity. Если файл уже существует, он будет перезаписан.
            var stream = File.Create(Path.Combine(Application.dataPath, "Path.txt"));
            //todo comment: Подумайте для чего нужна эта строка? (а потом проверьте догадку, закомментировав) 
            // Ответ:Эта строка закрывает поток записи в файл, что позволяет сохранить изменения и освободить ресурсы.
            // Если ее закомментировать, файл может остаться открытым, что приведет к ошибкам при попытке доступа к нему.
            stream.Dispose();
            UnityEditor.AssetDatabase.Refresh();
            //В Unity можно искать объекты по их типу, для этого используется префикс "t:"
            //После нахождения, Юнити возвращает массив гуидов (которые в мета-файлах задаются, например)
            var guids = UnityEditor.AssetDatabase.FindAssets("t:TextAsset");
            foreach (var guid in guids)
            {
                //Этой командой можно получить путь к ассету через его гуид
                var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                //Этой командой можно загрузить сам ассет
                var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                //todo comment: Для чего нужны эти проверки?
                // Ответ: Эти проверки позволяют избежать ошибок при попытке доступа к null-ассету или ассету с другим именем.
                if (asset != null && asset.name == "Path")
                {
                    _json = asset;
                    UnityEditor.EditorUtility.SetDirty(this);
                    UnityEditor.AssetDatabase.SaveAssets();
                    UnityEditor.AssetDatabase.Refresh();
                    //todo comment: Почему мы здесь выходим, а не продолжаем итерироваться?
                    //Ответ: Мы выходим, потому что нашли нужный ассет и больше не нужно продолжать итерацию.
                    return;
                }
            }
        }

        private void OnDestroy()
        {
            if (_json == null)
            {
                Debug.LogError("Please, create TextAsset and add in field _json");
                return;
            }

            var json = JsonUtility.ToJson(this, true);

            var assetPath = UnityEditor.AssetDatabase.GetAssetPath(_json);
            var relativePath = assetPath.Substring("Assets/".Length); 
            var fullPath = Path.Combine(Application.dataPath, relativePath);

            File.WriteAllText(fullPath, json);
            UnityEditor.EditorUtility.SetDirty(_json);
            UnityEditor.AssetDatabase.SaveAssets();
            UnityEditor.AssetDatabase.Refresh();

        }
#endif
    }
}