import { beforeEach, expect, jest, test } from '@jest/globals'
import { fireEvent, render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import RegisterForm from './RegisterForm.jsx'
import { register } from './api.js'

jest.mock('./api.js', () => ({
  register: jest.fn(),
}))

beforeEach(() => {
  register.mockReset()
})

async function fillRegistration(user) {
  await user.type(screen.getByLabelText('Name'), 'Demo Student')
  fireEvent.change(screen.getByLabelText('Date of birth'), {
    target: { value: '2002-06-15' },
  })
  await user.selectOptions(screen.getByLabelText('Designation'), 'Student')
  await user.type(screen.getByLabelText('Email'), 'student@example.test')
  await user.type(screen.getByLabelText('Password'), 'DemoStudent123!')
}

test('submits the registration details and returns to sign-in on success', async () => {
  const user = userEvent.setup()
  const onRegistered = jest.fn()
  register.mockResolvedValue(undefined)

  render(<RegisterForm onRegistered={onRegistered} onCancel={jest.fn()} />)

  await fillRegistration(user)
  await user.click(screen.getByRole('button', { name: 'Register' }))

  await waitFor(() => {
    expect(onRegistered).toHaveBeenCalledWith('student@example.test')
  })

  expect(register).toHaveBeenCalledWith({
    name: 'Demo Student',
    dateOfBirth: '2002-06-15',
    designation: 'Student',
    email: 'student@example.test',
    password: 'DemoStudent123!',
  })
})

test('shows an error and stays on the form when the email is already registered', async () => {
  const user = userEvent.setup()
  const onRegistered = jest.fn()
  register.mockRejectedValue({ response: { status: 409 } })

  render(<RegisterForm onRegistered={onRegistered} onCancel={jest.fn()} />)

  await fillRegistration(user)
  await user.click(screen.getByRole('button', { name: 'Register' }))

  expect(await screen.findByRole('alert')).toHaveTextContent(
    'That email is already registered.',
  )
  expect(onRegistered).not.toHaveBeenCalled()
})