import { useEffect, useState } from 'react'
import { listCourses, login } from './api.js'
import Courses from './Courses.jsx'
import RegisterForm from './RegisterForm.jsx'

const sessionKey = 'course-catalog-day3-session'

function readSession() {
    try {
        const saved = JSON.parse(sessionStorage.getItem(sessionKey))
        return typeof saved?.token === 'string' && saved.token ? saved : null
    } catch {
        return null
    }
}

export default function App() {
    const [email, setEmail] = useState('')
    const [password, setPassword] = useState('')
    const [session, setSession] = useState(readSession)
    const [courses, setCourses] = useState(null)
    const [error, setError] = useState('')
    const [signingIn, setSigningIn] = useState(false)
    const [showRegistration, setShowRegistration] = useState(false)

    useEffect(() => {
        if (!session) return

        let ignore = false

        listCourses(session.token)
            .then((courseList) => {
                if (!ignore) setCourses(courseList)
            })
            .catch((requestError) => {
                if (ignore) return

                if (requestError.response?.status === 401) {
                    sessionStorage.removeItem(sessionKey)
                    setSession(null)
                    setCourses(null)
                    setError('Your session has expired. Please sign in again.')
                    return
                }

                setError('Could not load courses. Refresh the page to try again.')
            })

        return () => {
            ignore = true
        }
    }, [session])

    async function handleLogin(event) {
        event.preventDefault()
        setError('')
        setSigningIn(true)

        try {
            const account = await login({ email, password })
            sessionStorage.setItem(sessionKey, JSON.stringify(account))
            setCourses(null)
            setSession(account)
            setPassword('')
        } catch (requestError) {
            setError(
                requestError.response?.status === 401
                    ? 'Invalid email or password.'
                    : 'Could not sign in. Check that the API is running.',
            )
        } finally {
            setSigningIn(false)
        }
    }

    function handleLogout() {
        sessionStorage.removeItem(sessionKey)
        setSession(null)
        setCourses(null)
        setError('')
    }

    function openRegistration() {
        setError('')
        setPassword('')
        setShowRegistration(true)
    }

    function handleRegistered(registeredEmail) {
        setEmail(registeredEmail)
        setPassword('')
        setShowRegistration(false)
    }

    return (
        <main>
            <h1>Course Catalog</h1>
            {error && <p role="alert">{error}</p>}

            {session ? (
                <section>
                    <p>Signed in as {session.name} ({session.role})</p>
                    <button type="button" onClick={handleLogout}>
                        Sign out
                    </button>

                    {courses === null && !error && (
                        <p role="status">Loading courses…</p>
                    )}

                    {courses !== null && (
                        <Courses session={session} initialCourses={courses} />
                    )}
                </section>
            ) : showRegistration ? (
                <RegisterForm
                    onRegistered={handleRegistered}
                    onCancel={() => setShowRegistration(false)}
                />
            ) : (
                <form onSubmit={handleLogin}>
                    <h2>Sign in</h2>

                    <label>
                        Email
                        <input
                            type="email"
                            value={email}
                            onChange={(event) => setEmail(event.target.value)}
                            autoComplete="username"
                            required
                        />
                    </label>

                    <label>
                        Password
                        <input
                            type="password"
                            value={password}
                            onChange={(event) => setPassword(event.target.value)}
                            autoComplete="current-password"
                            required
                        />
                    </label>

                    <button type="submit" disabled={signingIn}>
                        {signingIn ? 'Signing in…' : 'Sign in'}
                    </button>

                    <button
                        type="button"
                        onClick={openRegistration}
                        disabled={signingIn}
                    >
                        Create an account
                    </button>
                </form>
            )}
        </main>
    )
}