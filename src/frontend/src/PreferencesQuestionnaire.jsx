import { useEffect, useState } from "react";

const interestsOptions = [
  "History and architecture",
  "Art and museums",
  "Nature and walking",
  "Events and festivals",
  "Theatre and cultural activities",
];

const travelStyleOptions = [
  "Independent exploration",
  "Guided or organised experiences",
  "Both",
];

const timeOptions = ["A few hours", "Half a day", "A full day"];

function PreferencesQuestionnaire({ authToken, onBack }) {
  const [interests, setInterests] = useState([]);
  const [travelStyle, setTravelStyle] = useState("");
  const [timeAvailability, setTimeAvailability] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");

  useEffect(() => {
    async function loadPreferences() {
      try {
        const response = await fetch(
          "https://localhost:7067/api/UserPreferences",
          {
            headers: {
              Authorization: `Bearer ${authToken}`,
            },
          },
        );

        if (response.ok) {
          const preferences = await response.json();
          setInterests(preferences.interests ?? []);
          setTravelStyle(preferences.travelStyle ?? "");
          setTimeAvailability(preferences.timeAvailability ?? "");
        } else if (response.status !== 404) {
          setError("Unable to load preferences.");
        }
      } catch (error) {
        console.error("Preferences loading failed:", error);
        setError("Unable to connect to the server.");
      } finally {
        setLoading(false);
      }
    }

    loadPreferences();
  }, [authToken]);

  const toggleInterest = (interest) => {
    setInterests((current) =>
      current.includes(interest)
        ? current.filter((item) => item !== interest)
        : [...current, interest],
    );
  };

  const handleSubmit = async (event) => {
    event.preventDefault();
    setMessage("");
    setError("");

    if (interests.length === 0 || !travelStyle || !timeAvailability) {
      setError("Please answer all three questions.");
      return;
    }

    setSaving(true);

    try {
      const response = await fetch(
        "https://localhost:7067/api/UserPreferences",
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${authToken}`,
          },
          body: JSON.stringify({
            interests,
            travelStyle,
            timeAvailability,
          }),
        },
      );

      if (response.ok) {
        setMessage("Preferences saved successfully.");
      } else {
        setError("Unable to save preferences.");
      }
    } catch (error) {
      console.error("Preferences saving failed:", error);
      setError("Unable to connect to the server.");
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return <p>Loading preferences...</p>;
  }

  return (
    <section className="preferences-page">
      <button type="button" 
	className="preferences-back-button"
	onClick={onBack}>
        ← Back to homepage
      </button>

      <h2>Personalise your Gradara experience</h2>
      <p>Tell us what you enjoy to receive personalised recommendations.</p>

      <form onSubmit={handleSubmit}>
        <fieldset>
          <legend>1. What are you interested in?</legend>
          <p>Select one or more interests.</p>

          {interestsOptions.map((interest) => (
            <label key={interest}>
              <input
                type="checkbox"
                checked={interests.includes(interest)}
                onChange={() => toggleInterest(interest)}
              />
              {interest}
            </label>
          ))}
        </fieldset>

        <fieldset>
          <legend>2. How do you prefer to explore?</legend>

          {travelStyleOptions.map((style) => (
            <label key={style}>
              <input
                type="radio"
                name="travelStyle"
                value={style}
                checked={travelStyle === style}
                onChange={() => setTravelStyle(style)}
              />
              {style}
            </label>
          ))}
        </fieldset>

        <fieldset>
          <legend>3. How much time do you have?</legend>

          {timeOptions.map((option) => (
            <label key={option}>
              <input
                type="radio"
                name="timeAvailability"
                value={option}
                checked={timeAvailability === option}
                onChange={() => setTimeAvailability(option)}
              />
              {option}
            </label>
          ))}
        </fieldset>

        {error && <p role="alert">{error}</p>}
        {message && <p role="status">{message}</p>}

        <button type="submit" disabled={saving}>
          {saving ? "Saving..." : "Save preferences"}
        </button>
      </form>
    </section>
  );
}

export default PreferencesQuestionnaire;
