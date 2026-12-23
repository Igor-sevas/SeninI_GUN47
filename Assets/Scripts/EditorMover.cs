using UnityEngine;

namespace DefaultNamespace
{

    [RequireComponent(typeof(PositionSaver))]
    public class EditorMover : MonoBehaviour
    {
        private PositionSaver _save;
        [SerializeField, ReadOnly]
        private float _currentDelay;

        //todo comment: Что произойдёт, если _delay > _duration?
        //Ответ: Если _delay больше _duration, то запись позиции объекта может не произойти ни разу,
        //так как время выполнения метода Update будет меньше времени задержки между записями.
        [SerializeField, ReadOnly, Range(0.2f, 1.0f)]
        private float _delay = 0.5f;
        [SerializeField, ReadOnly, Min(0.2f)]
        private float _duration = 5f;

        private void Start()
        {
            //todo comment: Почему этот поиск производится здесь, а не в начале метода Update?
            //Ответ: Поиск компонента PositionSaver в методе Start выполняется один раз при инициализации, что повышает производительность,
            //в то время как поиск в методе Update выполнялся бы каждый кадр, что неэффективно.
            if (_delay < _duration)

            { 
            _duration = _delay * 5;
            }

            
            _save = GetComponent<PositionSaver>();
            _save.Records.Clear();
        }

        private void Update()
        {
            _duration -= Time.deltaTime;
            if (_duration <= 0f)
            {
                enabled = false;
                Debug.Log($"<b>{name}</b> finished", this);
                return;
            }

            //todo comment: Почему не написать (_delay -= Time.deltaTime;) по аналогии с полем _duration?
            //Ответ: Использование отдельного поля _currentDelay позволяет отслеживать оставшееся время до следующей записи позиции,
            //в то время как поле _delay хранит фиксированное значение задержки между записями.
            _currentDelay -= Time.deltaTime;
            if (_currentDelay <= 0f)
            {
                _currentDelay = _delay;
                _save.Records.Add(new PositionSaver.Data
                {
                    Position = transform.position,
                    //todo comment: Для чего сохраняется значение игрового времени?
                    //Ответ: Сохранение значения игрового времени позволяет воспроизводить движение объекта с учетом времени, прошедшего между записями,
                    //что обеспечивает корректную интерполяцию и синхронизацию при воспроизведении.
                    Time = Time.time,
                });
            }
        }
    }
}