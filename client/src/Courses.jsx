import { useState } from 'react'
import { createCourse, deleteCourse, updateCourse } from './api.js'

export default function Courses({ session, initialCourses }) {
  const [courses, setCourses] = useState(initialCourses)
  const [editor, setEditor] = useState(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')

  const isTeacher = session.role === 'Teacher'

  function openEditor(course) {
    setError('')
    setEditor(
      course
        ? { id: course.id, title: course.title, description: course.description }
        : { title: '', description: '' },
    )
  }

  async function handleSave(event) {
    event.preventDefault()
    setError('')
    setBusy(true)

    const details = {
      title: editor.title.trim(),
      description: editor.description.trim(),
    }

    try {
      if (editor.id) {
        await updateCourse(session.token, editor.id, details)
        setCourses((current) => current.map((course) =>
          course.id === editor.id ? { ...course, ...details } : course,
        ))
      } else {
        const saved = await createCourse(session.token, details)
        setCourses((current) => [...current, saved])
      }

      setEditor(null)
    } catch (requestError) {
      setError(requestError.response?.data?.title || 'Could not save the course.')
    } finally {
      setBusy(false)
    }
  }

  async function handleDelete(course) {
    if (!window.confirm(`Delete "${course.title}"?`)) return

    setError('')
    setBusy(true)

    try {
      await deleteCourse(session.token, course.id)
      setCourses((current) => current.filter((item) => item.id !== course.id))
      if (editor?.id === course.id) setEditor(null)
    } catch {
      setError('Could not delete the course.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <section aria-labelledby="courses-heading">
      <h2 id="courses-heading">Courses</h2>
      {error && <p role="alert">{error}</p>}

      {isTeacher && (
        <button type="button" disabled={busy} onClick={() => openEditor()}>
          Add course
        </button>
      )}

      {isTeacher && editor && (
        <form onSubmit={handleSave}>
          <h3>{editor.id ? 'Edit course' : 'Add course'}</h3>

          <label>
            Title
            <input
              value={editor.title}
              onChange={(event) => setEditor({ ...editor, title: event.target.value })}
              maxLength={150}
              required
              disabled={busy}
            />
          </label>

          <label>
            Description
            <textarea
              value={editor.description}
              onChange={(event) => setEditor({ ...editor, description: event.target.value })}
              maxLength={1000}
              required
              disabled={busy}
            />
          </label>

          <button type="submit" disabled={busy}>Save course</button>
          <button type="button" disabled={busy} onClick={() => setEditor(null)}>
            Cancel
          </button>
        </form>
      )}

      {courses.length === 0 && <p>No courses have been added yet.</p>}

      <ul>
        {courses.map((course) => (
          <li key={course.id}>
            <strong>{course.title}</strong>
            <p>{course.description}</p>

            {isTeacher && (
              <>
                <button type="button" disabled={busy} onClick={() => openEditor(course)}>
                  Edit
                </button>
                <button type="button" disabled={busy} onClick={() => handleDelete(course)}>
                  Delete
                </button>
              </>
            )}
          </li>
        ))}
      </ul>
    </section>
  )
}