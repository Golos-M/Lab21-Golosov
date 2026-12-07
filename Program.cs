using System.Collections.Generic;
// List<int> numbers = new List<int>();
// List<string> tasks = new List<string>();

// List<string> tasks = new List<string>();
// List<string> tasks = new List<string> { "Код", "Тест", "Код" };
// tasks.Add("Отчёт");
// tasks.Insert(1, "План");
// Console.WriteLine(tasks.Count);



// bool InsertTaskSafe(List<string> tasks, int index, string title)
// {
//     if (index < 0 || index > tasks.Count)
//     {
//         return false;
//     }

//     tasks.Insert(index, title);
//     return true;
// }
// Console.WriteLine(InsertTaskSafe(tasks, 99, "PYP"));



// List<string> emptyTasks = new List<string>();
// emptyTasks.Add("Код");
// Console.WriteLine(emptyTasks.Count);

// Console.WriteLine(tasks[0]);
// Console.WriteLine(tasks[tasks.Count - 1]);


// List<string> editableTasks = new List<string> { "Черновик" };
// editableTasks[0] = "Готово";
// Console.WriteLine(editableTasks[0]);
// Console.WriteLine(editableTasks.Count);

// List<string> tasks = new List<string> { "Код", "Тест", "Код" };
void PrintTasks(List<string> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Список пуст");
        return;
    }

    for (int i = 0; i < tasks.Count; i++)
    {
        Console.WriteLine($"{i}: {tasks[i]}");
    }
}
// PrintTasks(tasks);


// List<string> removedTasks = new List<string> { "Код", "Тест", "Код" };

// bool removed = removedTasks.Remove("Код");
// Console.WriteLine(removed);
// PrintTasks(removedTasks);


// Console.WriteLine(removedTasks.Remove("Экзамен"));
// Console.WriteLine(removedTasks.Count);
// removedTasks.RemoveAt(1);
// PrintTasks(removedTasks);


bool RemoveTaskAtSafe(List<string> tasks, int index)
{
    if (index < 0 || index >= tasks.Count)
    {

        return false;
    }
    else
    {
        tasks.RemoveAt(index);
        return true;
    }
}



// List<int> scores = new List<int> { 10, 20, 30 };
// scores.RemoveAt(1);
// Console.WriteLine(string.Join(" ", scores));



// List<string> searchableTasks = new List<string> { "Код", "Тест", "Код" };
// Console.WriteLine(searchableTasks.Contains("Код"));
// Console.WriteLine(searchableTasks.Contains("План"));
// Console.WriteLine(searchableTasks.IndexOf("Код"));
// Console.WriteLine(searchableTasks.IndexOf("План"));


// int index = searchableTasks.IndexOf("Тест");

// if (index >= 0)
// {
//     Console.WriteLine($"Первый индекс: {index}");
// }
// else
// {
//     Console.WriteLine("Задача не найдена");
// }



// List<string> clearedTasks = new List<string> { "Код", "Тест" };

// clearedTasks.Clear();
// Console.WriteLine(clearedTasks.Count);
// PrintTasks(clearedTasks);


// Console.Write("Сколько задач добавить сначала: ");
// int count = Convert.ToInt32(Console.ReadLine());

// List<string> tasks = new List<string>();

// for (int i = 0; i < count; i++)
// {
//     Console.Write($"Задача {i + 1}: ");
//     string title = Console.ReadLine() ?? "";
//     tasks.Add(title);
// }
// PrintTasks(tasks);
// Console.Write("добавить задачу");
// string t = Console.ReadLine();
// tasks.Add(t);
// Console.Write("задача добавлена");

// Console.Write("добавить задачу");
// string t1 = Console.ReadLine();
// Console.Write("индекс задачи");
// int i1 = Convert.ToInt32(Console.ReadLine());
// bool InsertTaskSafe(List<string> tasks, int index, string title)
// {
//     if (index < 0 || index > tasks.Count)
//     {
//         return false;
//     }

//     tasks.Insert(index, title);
//     return true;
// }
// if (InsertTaskSafe(tasks, i1, t1) == true)
// {
//     Console.WriteLine("Задача вставлена");
// }
// else
// {
//     Console.WriteLine("Недопустимый индекс вставки");
// }
// InsertTaskSafe(tasks, i1, t1);
// Console.Write("Введите название задачи для удаления: ");
// string taskToRemove = Console.ReadLine();

// if (tasks.Remove(taskToRemove))
// {
//     Console.WriteLine("Первое совпадение удалено");
// }
// else
// {
//     Console.WriteLine("Задача не найдена");
// }
// Console.Write("Введите индекс задачи для удаления: ");
// int i2 = Convert.ToInt32(Console.ReadLine());
// RemoveTaskAtSafe(tasks,i2);
// if (RemoveTaskAtSafe(tasks, i2) == true)
// {
//     Console.WriteLine("Задача по индексу удалена");
// }
// else
// {
//     Console.WriteLine("Недопустимый индекс удаления");
// }
// Console.Write("Введите название задачи для поиска: ");
// string t3 = Console.ReadLine();
// int i3 = tasks.IndexOf(t3);
// if (i3 != -1)
// {
//     Console.WriteLine(i3);
// }
// else
// {
//     Console.WriteLine("Задача не найдена");
// }
// Console.WriteLine($"Итоговое количество элементов: {tasks.Count}");
// PrintTasks(tasks);


// List<string> test = new List<string>();

// Console.WriteLine(InsertTaskSafe(test, 0, "Код"));
// Console.WriteLine(InsertTaskSafe(test, test.Count, "Тест"));
// Console.WriteLine(InsertTaskSafe(test, -1, "Ошибка"));
// Console.WriteLine(InsertTaskSafe(test, test.Count + 1, "Ошибка"));
// Console.WriteLine(RemoveTaskAtSafe(test, test.Count));
// Console.WriteLine(RemoveTaskAtSafe(test, -1));
// Console.WriteLine(RemoveTaskAtSafe(test, 0));
// Console.WriteLine(RemoveTaskAtSafe(test, 0));
// Console.WriteLine(RemoveTaskAtSafe(test, 0));
// PrintTasks(test);

List<string> tasks = new List<string> { "Код", "Тест", "Код" };
int CountTask(List<string> tasks, string title)
{
    int b = 0;
    for (int i = 0; i < tasks.Count; i++)
    {
        if (tasks[i] == title)
        {
            b++;
        }
    }
    return b;
}
Console.WriteLine(CountTask(tasks,"План"));