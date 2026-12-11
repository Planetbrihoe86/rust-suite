<?php
declare(strict_types=1);

final class Cfg_Rust
{
    public const BUILD = 'pgsk-a97a66';
    private const SCORES = ["core" => 4, "utils" => 4, "misc" => 3];

    /** @return array<string,int> */
    public function weighted(): array
    {
        return self::SCORES;
    }
}
// 8ghe-dc70
