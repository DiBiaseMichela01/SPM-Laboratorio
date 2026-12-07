import { useEffect, useState } from 'react'
import TourismDetail from './TourismDetail'
function HomePage({ authToken, onLogout }) {
    const [userEmail, setUserEmail] = useState('')
    const [tourismContents, setTourismContents] = useState([])
    const [isProfileMenuOpen, setIsProfileMenuOpen] = useState(false)
    const [selectedContent, setSelectedContent] = useState(null)
    const [selectedCategory, setSelectedCategory] = useState('all')
    useEffect(() => {
        async function loadProfile() {
            try {
                const response = await fetch(
                    'https://localhost:7067/api/Auth/me',
                    {
                        headers: {
                            Authorization: `Bearer ${authToken}`
                        }
                    }
                )

                console.log('Profile HTTP status:', response.status)

                if (response.ok) {
                    const profile = await response.json()
                    setUserEmail(profile.email)
                    console.log('Profile email received:', Boolean(profile.email))
                }
            } catch (error) {
                console.error('Profile request failed:', error)
            }
        }

        loadProfile()
    }, [authToken])

    useEffect(() => {
        async function loadTourismContents() {
            if (!authToken) return

            try {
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
                    setTourismContents(contents)

                    console.log('Tourism records retrieved:', contents.length)
                } else {
                    console.error('Tourism content loading failed:', response.status)
                }
            } catch (error) {
                console.error('Tourism content request failed:', error)
            }
        }

        loadTourismContents()
    }, [authToken])


    if (selectedContent) {
        return (
            <TourismDetail
                content={selectedContent}
                onBack={() => setSelectedContent(null)}
            />
        )
    }

    return (
        <section className="home-page">
            <header className="home-header">
                <img
                    src="/tourism-icon.svg"
                    alt="Tourism PWA compass logo"
                    className="app-logo"
                />
                <h1>Tourism PWA</h1>

                <div className="header-profile">
                    <button
                        type="button"
                        className="profile-trigger"
                        onClick={() => setIsProfileMenuOpen(!isProfileMenuOpen)}
                        aria-expanded={isProfileMenuOpen}
                        aria-label="Profile menu"
                    >

                    <svg viewBox="0 0 24 24" aria-hidden="true">
                        <circle cx="12" cy="8" r="4" />
                        <path d="M4 21c0-5 3.5-8 8-8s8 3 8 8" />
                    </svg>
                    <div className="profile-text">
                        <strong>My profile</strong>
                        <span>{userEmail || 'Loading...'}</span>
                        </div>
                    </button>
                    {isProfileMenuOpen && (
                        <div className="profile-dropdown">
                            <button
                                type="button"
                                className="logout-button"
                                onClick={onLogout}
                            >
                                <svg viewBox="0 0 24 24" aria-hidden="true">
                                    <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4M16 17l5-5-5-5M21 12H9" />
                                </svg>
                                Logout
                            </button>
                        </div>
                    )}
                </div>

            </header>

            <div className="home-hero">
                <h2>Discover Gradara</h2>
                <p>Explore places, events, paths and articles.</p>
            </div>

            <section className="home-categories">
                <h2>Explore by category</h2>
                <button
                    type="button"
                    className="all-categories-button"
                    onClick={() => setSelectedCategory('all')}
                >
                    <span className="all-categories-icon">▦</span>
                    All categories
                    <span aria-hidden="true">→</span>
                </button>


                <div className="category-grid">
                    <article
                        className={`category-card ${selectedCategory === 'cultural-institutes-or-sites'
                                ? 'category-card-active'
                                : ''
                            }`}
                        onClick={() => setSelectedCategory('cultural-institutes-or-sites')}
                        role="button"
                        tabIndex={0}
                        aria-pressed={selectedCategory === 'cultural-institutes-or-sites'}
                        onKeyDown={(event) => {
                            if (event.key === 'Enter' || event.key === ' ') {
                                event.preventDefault()
                                setSelectedCategory('cultural-institutes-or-sites')
                            }
                        }}
                    >
                        <svg viewBox="0 0 24 24" aria-hidden="true">
                            <path d="M3 10h18M5 10v10m5-10v10m4-10v10m5-10v10M2 21h20M12 2 2 8h20L12 2Z" />
                        </svg>
                        <h3>Cultural Sites</h3>
                        <p>Museums, monuments and places of interest</p>
                    </article>

                    <article
                        className={`category-card ${selectedCategory === 'public-events'
                                ? 'category-card-active'
                                : ''
                            }`}
                        onClick={() => setSelectedCategory('public-events')}
                        role="button"
                        tabIndex={0}
                        aria-pressed={selectedCategory === 'public-events'}
                        onKeyDown={(event) => {
                            if (event.key === 'Enter' || event.key === ' ') {
                                event.preventDefault()
                                setSelectedCategory('public-events')
                            }
                        }}
                    >
                        <svg viewBox="0 0 24 24" aria-hidden="true">
                            <rect x="3" y="5" width="18" height="16" rx="2" />
                            <path d="M7 3v4M17 3v4M3 10h18M8 14h2M14 14h2M8 18h2" />
                        </svg>
                        <h3>Public Events</h3>
                        <p>Exhibitions, shows and local events</p>
                    </article>

                    <article
                        className={`category-card ${selectedCategory === 'paths'
                                ? 'category-card-active'
                                : ''
                            }`}
                        onClick={() => setSelectedCategory('paths')}
                        role="button"
                        tabIndex={0}
                        aria-pressed={selectedCategory === 'paths'}
                        onKeyDown={(event) => {
                            if (event.key === 'Enter' || event.key === ' ') {
                                event.preventDefault()
                                setSelectedCategory('paths')
                            }
                        }}
                    >
                        <svg viewBox="0 0 24 24" aria-hidden="true">
                            <circle cx="6" cy="5" r="2" />
                            <circle cx="18" cy="19" r="2" />
                            <path d="M6 7v3a4 4 0 0 0 4 4h4a4 4 0 0 1 4 4" />
                        </svg>
                        <h3>Paths</h3>
                        <p>Itineraries to discover the area</p>
                    </article>

                    <article
                        className={`category-card ${selectedCategory === 'articles'
                                ? 'category-card-active'
                                : ''
                            }`}
                        onClick={() => setSelectedCategory('articles')}
                        role="button"
                        tabIndex={0}
                        aria-pressed={selectedCategory === 'articles'}
                        onKeyDown={(event) => {
                            if (event.key === 'Enter' || event.key === ' ') {
                                event.preventDefault()
                                setSelectedCategory('articles')
                            }
                        }}
                    >
                        <svg viewBox="0 0 24 24" aria-hidden="true">
                            <path d="M12 7C9 5 6 5 3 6v14c3-1 6-1 9 1 3-2 6-2 9-1V6c-3-1-6-1-9 1ZM12 7v14" />
                        </svg>
                        <h3>Articles</h3>
                        <p>Stories, insights and curiosities</p>
                    </article>
                </div>

            </section>

            {(selectedCategory === 'all' ||
                selectedCategory === 'cultural-institutes-or-sites') && (
                    <section className="tourism-content-section">
                    <h2>Cultural Sites</h2>

                        <div className="tourism-content-grid">
                            {tourismContents
                                .filter((content) =>
                                    content.category === 'cultural-institutes-or-sites'
                                )
                                .map((content) => (
                                    <article key={content.id} className="tourism-content-card">
                                        {content.imagePath && (
                                            <img
                                                src={`https://eppoi.io${content.imagePath.replace('primary-thumb-', 'primary-')}`}
                                                alt={content.name}
                                                className="tourism-content-image"
                                                loading="lazy"
                                                onError={(event) => {
                                                    event.currentTarget.style.display = 'none'
                                                }}
                                            />
                                        )}
                                        <h3>{content.name}</h3>
                                        <p>{content.typology}</p>
                                        <p>
                                            {content.description?.length > 150
                                                ? `${content.description.slice(0, 150)}...`
                                                : content.description}
                                        </p>
                                        <button
                                            type="button"
                                            className="tourism-read-more"
                                            onClick={() => setSelectedContent(content)}
                                        >
                                            Read more
                                        </button>
                                    </article>
                                ))}
                        </div>
                    </section>
                )}

            {(selectedCategory === 'all' ||
                selectedCategory === 'public-events') && (
                    <section className="tourism-content-section">
                        <h2>Public Events</h2>

                        <div className="tourism-content-grid">
                            {tourismContents
                                .filter((content) => content.category === 'public-events')
                                .map((content) => (
                                    <article key={content.id} className="tourism-content-card">
                                        {content.imagePath && (
                                            <img
                                                src={`https://eppoi.io${content.imagePath.replace('primary-thumb-', 'primary-')}`}
                                                alt={content.name}
                                                className="tourism-content-image"
                                                loading="lazy"
                                                onError={(event) => {
                                                    event.currentTarget.style.display = 'none'
                                                }}
                                            />
                                        )}
                                        <h3>{content.name}</h3>
                                        <p>
                                            {content.description?.length > 150
                                                ? `${content.description.slice(0, 150)}...`
                                                : content.description}
                                        </p>
                                        <button
                                            type="button"
                                            className="tourism-read-more"
                                            onClick={() => setSelectedContent(content)}
                                        >
                                            Read more
                                        </button>
                                    </article>
                                ))}
                        </div>
                    </section>
                )}
            {(selectedCategory === 'all' ||
                selectedCategory === 'paths') && (
                    <section className="tourism-content-section">
                        <h2>Paths</h2>

                        <div className="tourism-content-grid">
                            {tourismContents
                                .filter((content) => content.category === 'paths')
                                .map((content) => (
                                    <article key={content.id} className="tourism-content-card">
                                        {content.imagePath && (
                                            <img
                                                src={`https://eppoi.io${content.imagePath.replace('primary-thumb-', 'primary-')}`}
                                                alt={content.name}
                                                className="tourism-content-image"
                                                loading="lazy"
                                                onError={(event) => {
                                                    event.currentTarget.style.display = 'none'
                                                }}
                                            />
                                        )}
                                        <h3>{content.name}</h3>
                                        <p>{content.typology}</p>
                                        <p>
                                            {content.description?.length > 150
                                                ? `${content.description.slice(0, 150)}...`
                                                : content.description}
                                        </p>
                                        <button
                                            type="button"
                                            className="tourism-read-more"
                                            onClick={() => setSelectedContent(content)}
                                        >
                                            Read more
                                        </button>
                                    </article>
                                ))}
                        </div>
                    </section>
                )}

            {(selectedCategory === 'all' ||
                selectedCategory === 'articles') && (
                    <section className="tourism-content-section">
                        <h2>Articles</h2>

                        <div className="tourism-content-grid">
                            {tourismContents
                                .filter((content) => content.category === 'articles')
                                .map((content) => (
                                    <article key={content.id} className="tourism-content-card">
                                        {content.imagePath && (
                                            <img
                                                src={`https://eppoi.io${content.imagePath.replace('primary-thumb-', 'primary-')}`}
                                                alt={content.name}
                                                className="tourism-content-image"
                                                loading="lazy"
                                                onError={(event) => {
                                                    event.currentTarget.style.display = 'none'
                                                }}
                                            />
                                        )}
                                        <h3>{content.name}</h3>
                                        <p>{content.typology}</p>
                                        <p>
                                            {content.description?.length > 150
                                                ? `${content.description.slice(0, 150)}...`
                                                : content.description}
                                        </p>
                                        <button
                                            type="button"
                                            className="tourism-read-more"
                                            onClick={() => setSelectedContent(content)}
                                        >
                                            Read more
                                        </button>
                                    </article>
                                ))}
                        </div>
                    </section>

                )}
        </section>
    )
}

export default HomePage