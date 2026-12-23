using System;
using UnityEngine;

namespace DefaultNamespace
{
	[RequireComponent(typeof(PositionSaver))]
	public class ReplayMover : MonoBehaviour
	{
		[SerializeField, ReadOnly]
		private PositionSaver _save;
        [SerializeField, ReadOnly]
        private int _index;
        [SerializeField, ReadOnly]
        private PositionSaver.Data _prev;
        [SerializeField, ReadOnly]
        private float _duration;

		private void Start()
		{
            //todo comment: зачем нужны эти проверки?
            //Ответ: Проверяет наличие компонента PositionSaver и корректность данных в нем, чтобы избежать ошибок выполнения.
            if (!TryGetComponent(out _save) || _save.Records.Count == 0)
			{
				Debug.LogError("Records incorrect value", this);
                //todo comment: Для чего выключается этот компонент?
                //Ответ: компонент выключается, чтобы предотвратить дальнейшее выполнение кода, который зависит от корректных данных, и избежать возможных ошибок.
                enabled = false;
			}
		}

		private void Update()
		{
			var curr = _save.Records[_index];
            //todo comment: Что проверяет это условие (с какой целью)? 
            //Ответ: Проверяет, прошло ли текущее время больше времени записи, чтобы определить, нужно ли переходить к следующей записи и обновлять позицию объекта.
            if (Time.time > curr.Time)
			{
				_prev = curr;
				_index++;
                //todo comment: Для чего нужна эта проверка?
                //Ответ: Проверяет, достигнут ли конец списка записей, чтобы отключить компонент и завершить воспроизведение, предотвращая выход за пределы массива.
                if (_index >= _save.Records.Count)
				{
					enabled = false;
					Debug.Log($"<b>{name}</b> finished", this);
				}
			}
			//todo comment: Для чего производятся эти вычисления (как в дальнейшем они применяются)?
			//Ответ: Вычисляется прогресс воспроизведения между двумя записями, чтобы определить промежуточную позицию объекта.
			var delta = (Time.time - _prev.Time) / (curr.Time - _prev.Time);
			//todo comment: Зачем нужна эта проверка?
			//Ответ: Проверяет, является ли значение delta Not a Number, и заменяет его на 0, чтобы избежать ошибок при интерполяции.
			if (float.IsNaN(delta)) delta = 0f;
			//todo comment: Опишите, что происходит в этой строчке так подробно, насколько это возможно
			//Ответ: Выполняется линейная интерполяция между предыдущей и текущей позициями объекта, используя значение delta как коэффициент интерполяции.
			transform.position = Vector3.Lerp(_prev.Position, curr.Position, delta);
		}
	}
}