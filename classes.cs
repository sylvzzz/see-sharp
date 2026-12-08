using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;


// public permite usar em outros ficheiros
public class TodoTask
{
  public string title;
  public string description;
  public bool done;
  public TodoTask(string initTitle, string initDescription, bool initDone)
  {
    title = initTitle;
    description = initDescription;
    done = initDone;
  }

  public string ToString(int index)
    {
        return $"""
        ==============================
        ID:          {index}
        Title:       {title}
        Description: {description}
        Status:      {(done ? "Completed" : "Pending")}
        ==============================
        """;
    }
}



public class TaskManager
{
    public List<TodoTask> tasks;

    public TaskManager()
    {
        tasks = new();
    }

    public TodoTask? GetTask(string title)
    {
        return tasks.FirstOrDefault(
            task => task.title == title
        );
    }

    public void CompleteTask(int task_id)
    {
        tasks[task_id].done = true;
    }

    public void AddTask(TodoTask newTask)
    {
        tasks.Add(newTask);
    }

    public void TrashTask(int task_id)
    {
        tasks.RemoveAt(task_id);
    }

    public List<TodoTask> GetDoneTasks()
    {
        return tasks.Where(task => task.done).ToList();
    }

    public List<TodoTask> GetPendingTasks()
    {
        return tasks.Where(task => !task.done).ToList();
    }
}