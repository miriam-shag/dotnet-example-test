import { Component, OnInit } from '@angular/core';
import { TasksService, TaskItem } from '../../services/tasks.service';

@Component({
  selector: 'app-tasks-list',
  templateUrl: './tasks-list.component.html'
})
export class TasksListComponent implements OnInit {
  tasks: TaskItem[] = [];

  constructor(private tasksService: TasksService) {}

  ngOnInit(): void { this.loadTasks(); }

  loadTasks(): void { this.tasksService.getAll().subscribe(data => this.tasks = data); }

  // 🔧 משימה למועמד: להוסיף פעולה "עדכון משימה"
}