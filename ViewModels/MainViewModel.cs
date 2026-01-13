using CommunityToolkit.Mvvm.ComponentModel;
using ProphercyApp.Models;
using ProphercyApp.Services;
using System.Collections.ObjectModel;

namespace ProphercyApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly DataService dataService;

        [ObservableProperty]
        private ObservableCollection<Prophecy> recentProphecies;

        [ObservableProperty]
        private string currentProphecy = "Нажми, щоб отримати передбачення..";

        [ObservableProperty]
        private string userName = "Друже";

        private readonly string[] prophecyTemplates = new[] { 
            "Сьогодні тебе чекає несподівана зустріч!", 
            "Удача посміхнеться тобі в найближчий час.",
            "Твоя мрія скоро здійсниться!", 
            "Зірки радять бути обережним з новими знайомствами.",
            "Сьогодні твій щасливий день!",
            "Тебе чекає цікава пригода.",
            "Хтось думає про тебе прямо зараз.",
            "Найближчим часом отримаєш приємну новину.",
            "Твоя наполегливість принесе результат.", 
            "Сьогодні ідеальний день для нових починань!", 
            "Зірки кажуть: 'Ризикуй і виграєш!'",
            "Тебе чекає несподіваний подарунок.",
            "Найближчим часом зустрінеш цікаву людину.",
            "Твоє бажання збудеться через 7 днів.", 
            "Удача на твоєму боці!" };

        public MainViewModel() 
        {
            dataService= new DataService();
            RecentProphecies = new ObservableCollection<Prophecy>();


        }

        //Завдання 1. Завантажувати дані при створенні об'єкта MainViewModel
            2. Завантажувати пророцтва
            3. Отримати ім'я користувача з Preferences
            4. Команди Згенерувати пророцта, Відкрити стоірнку з історіями,  Кнопка виходу


    }
}
