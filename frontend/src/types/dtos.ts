export interface UserResponse {
  id: number;
  username: string;
  email: string;
  roleId: number;
  roleName: string | null;
  createdAt: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  usernameOrEmail: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiresAt: string;
  user: UserResponse;
}

export interface UpdateUserRoleRequest {
  roleId: number;
}

export interface ProjectResponse {
  id: number;
  name: string;
  description: string | null;
  ownerId: number;
  ownerUsername: string | null;
  createdAt: string;
  deadline: string | null;
}

export interface ProjectDetailResponse extends ProjectResponse {
  tasks: TaskResponse[];
}

export interface CreateProjectRequest {
  name: string;
  description: string | null;
  deadline: string | null;
}

export interface UpdateProjectRequest {
  name: string;
  description: string | null;
  deadline: string | null;
}

export interface TaskResponse {
  id: number;
  title: string;
  description: string | null;
  projectId: number;
  projectName: string | null;
  statusId: number;
  statusName: string | null;
  priorityId: number;
  priorityName: string | null;
  dueDate: string | null;
  createdAt: string;
}

export interface TaskAssignmentResponse {
  userId: number;
  username: string | null;
  taskItemId: number;
  assignedAt: string;
}

export interface TaskDetailResponse extends TaskResponse {
  assignments: TaskAssignmentResponse[];
  comments: CommentResponse[];
}

export interface CreateTaskRequest {
  title: string;
  description: string | null;
  projectId: number;
  statusId: number;
  priorityId: number;
  dueDate: string | null;
}

export interface UpdateTaskRequest {
  title: string;
  description: string | null;
  statusId: number;
  priorityId: number;
  dueDate: string | null;
}

export interface ChangeTaskStatusRequest {
  statusId: number;
}

export interface AssignUserRequest {
  userId: number;
}

export interface CommentResponse {
  id: number;
  content: string;
  taskItemId: number;
  userId: number;
  username: string | null;
  createdAt: string;
}

export interface CreateCommentRequest {
  content: string;
  taskItemId: number;
}
