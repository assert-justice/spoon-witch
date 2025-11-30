import sd_utils

if __name__ == "__main__":
    with sd_utils.Cli() as cli:
        cli.run(["butler", "push", "build/win", "etmm/spoon-witch:win"])
        cli.run(["butler", "push", "build/linux", "etmm/spoon-witch:linux"])
