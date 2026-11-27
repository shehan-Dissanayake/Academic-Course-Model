"""
Shared configuration for the Agentic AI subsystem.
Loads configuration from environment variables and local .env files.
"""

import os
from dotenv import load_dotenv

load_dotenv()


class Settings:
    # --- LLM (Groq) ---
    GROQ_API_KEY: str | None = os.getenv("GROQ_API_KEY")

    GROQ_MODEL: str = (
        os.getenv("GROQ_MODEL")
        or os.getenv("GROQ_MODEL_NAME")
        or "openai/gpt-oss-20b"
    )

    LLM_TEMPERATURE: float = float(
        os.getenv("LLM_TEMPERATURE", "0.3")
    )

    LLM_TIMEOUT_SECONDS: float = float(
        os.getenv("LLM_TIMEOUT_SECONDS", "8.0")
    )

    LLM_MAX_RETRIES: int = int(
        os.getenv("LLM_MAX_RETRIES", "2")
    )

    # --- Database ---
    DATABASE_URL: str | None = os.getenv("DATABASE_URL")

    # --- Service ---
    APP_ENV: str = os.getenv("APP_ENV", "development")

    # --- ASP.NET Core Backend ---
    ACM_BACKEND_URL: str = os.getenv(
        "ACM_BACKEND_URL",
        "http://localhost:5000"
    ).rstrip("/")

    ACM_BACKEND_TIMEOUT_SECONDS: float = float(
        os.getenv("ACM_BACKEND_TIMEOUT_SECONDS", "60")
    )

    # --- Internal service authentication ---
    INTERNAL_API_KEY: str | None = os.getenv("INTERNAL_API_KEY")


settings = Settings()