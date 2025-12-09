import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface TaskItem {
  id: number;
  title: string;
  isCompleted: boolean;
}

@Injectable({ providedIn: 'root' })
export class TasksService {
  private apiUrl = 'http://localhost:5000/api/tasks';

  constructor(private http: HttpClient) {}

  getAll(): Observable<TaskItem[]> { return this.http.get<TaskItem[]>(this.apiUrl); }
  add(task: Partial<TaskItem>): Observable<TaskItem> { return this.http.post<TaskItem>(this.apiUrl, task); }

  // 🔧 משימה למועמד: להוסיף מתודת update
}