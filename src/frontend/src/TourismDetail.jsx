
function TourismDetail({ content, onBack }) {
    if (!content) {
        return null
    }

    return (
        <section className="tourism-detail">
            <button
                type="button"
                className="tourism-back-button"
                onClick={onBack}
            >
                ← Back to attractions
            </button>

            <article className="tourism-detail-card">
                {content.imagePath && (
                    <img
                        src={`https://eppoi.io${content.imagePath.replace('primary-thumb-', 'primary-')}`}
                        alt={content.name}
                        className="tourism-detail-image"
                        onError={(event) => {
                            event.currentTarget.style.display = 'none'
                        }}
                    />
                )}

                <div className="tourism-detail-content">
                    <span className="tourism-detail-category">
                        {content.typology || content.category}
                    </span>

                    <h2>{content.name}</h2>

                    <p className="tourism-detail-location">
                        {content.municipality}
                    </p>

                    <h3>About this place</h3>

                    <p className="tourism-detail-description">
                        {content.description || 'No description available.'}
                    </p>
                </div>
            </article>
        </section>
    )
}

export default TourismDetail
