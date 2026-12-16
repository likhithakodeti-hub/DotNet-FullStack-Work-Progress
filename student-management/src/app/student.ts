
export interface Student {
  id: number;
  name: string;
  rollNumber: string;
  department: string;
  image: string;
  email: string;
  year: string;
}

export const students: Student[] = [
  {
    id: 101,
    name: 'Rahul Sharma',
    rollNumber: '22CSE001',
    department: 'CSE',
    image: 'https://i.pravatar.cc/150?img=12',
    email: 'rahul@gmail.com',
    year: '3rd Year'
  },
  {
    id: 102,
    name: 'Priya Reddy',
    rollNumber: '22ECE002',
    department: 'ECE',
    image: 'https://i.pravatar.cc/150?img=47',
    email: 'priya@gmail.com',
    year: '3rd Year'
  },
  {
    id: 103,
    name: 'Kiran Kumar',
    rollNumber: '22IT003',
    department: 'IT',
    image: 'https://i.pravatar.cc/150?img=13',
    email: 'kiran@gmail.com',
    year: '3rd Year'
  },
  {
    id: 104,
    name: 'Sneha Rao',
    rollNumber: '22CSE004',
    department: 'CSE',
    image: 'https://i.pravatar.cc/150?img=44',
    email: 'sneha@gmail.com',
    year: '3rd Year'
  },
  {
    id: 105,
    name: 'Arjun Varma',
    rollNumber: '22ECE005',
    department: 'ECE',
    image: 'https://i.pravatar.cc/150?img=14',
    email: 'arjun@gmail.com',
    year: '3rd Year'
  },
  {
    id: 106,
    name: 'Divya Sri',
    rollNumber: '22IT006',
    department: 'IT',
    image: 'https://i.pravatar.cc/150?img=45',
    email: 'divya@gmail.com',
    year: '3rd Year'
  }
];