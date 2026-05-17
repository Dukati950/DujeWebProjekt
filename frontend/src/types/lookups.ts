export const STATUSES = [
  { id: 1, name: "ToDo" },
  { id: 2, name: "InProgress" },
  { id: 3, name: "Done" },
] as const;

export const PRIORITIES = [
  { id: 1, name: "Low" },
  { id: 2, name: "Medium" },
  { id: 3, name: "High" },
] as const;

export const ROLES = [
  { id: 1, name: "Admin" },
  { id: 2, name: "User" },
] as const;

export type StatusId = (typeof STATUSES)[number]["id"];
export type PriorityId = (typeof PRIORITIES)[number]["id"];
export type RoleId = (typeof ROLES)[number]["id"];
