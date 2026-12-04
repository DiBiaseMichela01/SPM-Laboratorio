import { useState } from 'react'
import './App.css'
import LoginForm from './LoginForm'
import HomePage from './HomePage'

function App() {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [errors, setErrors] = useState({})
  const [successMessage, setSuccessMessage] = useState('')
  const [activeTab, setActiveTab] = useState('login')
  const [authToken, setAuthToken] = useState('')
  // Store tourism content received from the API
  const [tourismContents, setTourismContents] = useState(null)

  const handleRegister = async(event) => {
  event.preventDefault()
  setSuccessMessage('')
  setErrors({})
   if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim())) {
  setErrors({
    email: 'Please enter a valid email address.'
  })
  return
}

   if (password !== confirmPassword) {
      setErrors({
    confirmPassword: 'Passwords do not match.'
  })
    return
  }

    if (password.length < 8) {
  setErrors({
    password: 'Password must be at least 8 characters long.'
  })
  return
}

try {
const response = await fetch('https://localhost:7067/api/Auth/register', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    email: email,
    password: password,
    confirmPassword: confirmPassword
  })
})
if (response.ok) {
  setErrors({})
  setEmail('')
  setPassword('')
  setConfirmPassword('')
  setSuccessMessage('User registered successfully.')
} else if (response.status === 409) {
  setErrors({
    email: 'Email already registered.'
  })
} else {
  alert('Registration failed.')
}

} catch (error) {
  console.error('Registration request failed:', error)
  alert('Unable to connect to the server.')
}

    }


 if (authToken) {
     return <HomePage authToken={authToken} onLogout={() => setAuthToken(null)} />
 }


return (
  <main>

    <img
    src="/tourism-icon.svg"
    alt="Tourism PWA compass logo"
    className="app-logo"
  />

    <h1>Tourism PWA</h1>

  <div className="auth-tabs">
  <button
    type="button"
    onClick={() => setActiveTab('login')}
    aria-pressed={activeTab === 'login'}
  >
    Login
  </button>

  <button
    type="button"
    onClick={() => setActiveTab('register')}
    aria-pressed={activeTab === 'register'}
  >
    Register
  </button>
</div>

{activeTab === 'register' && (
  <>
    <h2>User Registration</h2>

<form onSubmit={handleRegister} noValidate>
<div>
<label htmlFor="email">Email</label>
<input
  type="email"
  id="email"
    aria-invalid={Boolean(errors.email)}
    value={email}
    onChange={(event) => {
      setEmail(event.target.value)
      setErrors((previousErrors) => ({
        ...previousErrors,
        email: ''
      }))
    }}
  />

  {errors.email && (
    <p className="error-message" role="alert">
      {errors.email}
    </p>
  )}
</div>

<div>
<label htmlFor="password">Password</label>
<input
  type="password"
  id="password"
  aria-invalid={Boolean(errors.password)}
  value={password}
  onChange={(event) => {
  setPassword(event.target.value)
  setErrors((previousErrors) => ({
    ...previousErrors,
    password: ''
  }))
}}
/>

{errors.password && (
  <p className="error-message" role="alert">
    {errors.password}
  </p>
)}

</div>

<div>
  <label htmlFor="confirmPassword">Confirm Password</label>
  <input
    type="password"
    id="confirmPassword"
    aria-invalid={Boolean(errors.confirmPassword)}
    value={confirmPassword}
    onChange={(event) => {
  setConfirmPassword(event.target.value)
  setErrors((previousErrors) => ({
    ...previousErrors,
    confirmPassword: ''
  }))
}}
  />
    {errors.confirmPassword && (
    <p className="error-message" role="alert">
      {errors.confirmPassword}
    </p>
  )}
</div>

<button type="submit">
  Register
</button>

{successMessage && (
  <p className="success-message" role="status">
    {successMessage}
  </p>
)}

</form>

  </>
)}

        {activeTab === 'login' && <LoginForm onLogin={setAuthToken} />}
        {authToken && (
            <p className="success-message" role="status">
                Authentication token available.
            </p>
        )}
        {authToken && (
            <button
                type="button"
                onClick={async () => {
                    try {
                        // Request protected tourism content
                        const response = await fetch(
                            'https://localhost:7067/api/TourismContent',
                            {
                                headers: {
                                    Authorization: `Bearer ${authToken}`
                                }
                            }
                        )

                        console.log('Tourism content HTTP status:', response.status)

                        if (response.ok) {
                            const contents = await response.json()

                            // Store the received tourism records
                            setTourismContents(contents)

                            console.log('Tourism content records:', contents)
                        }
                    } catch (error) {
                        console.error('Tourism content request failed:', error)
                    }
                }}
            >
                Load tourism content

            </button>
        )}
        {tourismContents !== null && tourismContents.length === 0 && (
            <p role="status">
                No tourism content available yet.
            </p>
        )}

  </main>
)
}

export default App
