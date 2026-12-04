import { expect, jest, test } from '@jest/globals'
import { render, screen } from '@testing-library/react'
import Courses from './Courses.jsx'

jest.mock('./api.js', () => ({
  createCourse: jest.fn(),
  updateCourse: jest.fn(),
  deleteCourse: jest.fn(),
}))

const initialCourses = [
  {
    id: 1,
    title: 'EF Core Basics',
    description: 'Code First demo course.',
    createdByUserId: 7,
  },
]

test('shows write controls to a Teacher', () => {
  render(
    <Courses
      session={{ role: 'Teacher', token: 'demo-token' }}
      initialCourses={initialCourses}
    />,
  )

  expect(screen.getByText('EF Core Basics')).toBeInTheDocument()
  expect(screen.getByRole('button', { name: 'Add course' })).toBeEnabled()
  expect(screen.getByRole('button', { name: 'Edit' })).toBeEnabled()
  expect(screen.getByRole('button', { name: 'Delete' })).toBeEnabled()
})

test('shows the course list without write controls to a Student', () => {
  render(
    <Courses
      session={{ role: 'Student', token: 'demo-token' }}
      initialCourses={initialCourses}
    />,
  )

  expect(screen.getByText('EF Core Basics')).toBeInTheDocument()
  expect(screen.queryByRole('button', { name: 'Add course' })).not.toBeInTheDocument()
  expect(screen.queryByRole('button', { name: 'Edit' })).not.toBeInTheDocument()
  expect(screen.queryByRole('button', { name: 'Delete' })).not.toBeInTheDocument()
})