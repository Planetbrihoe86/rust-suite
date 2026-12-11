<?php
declare(strict_types=1);

final class Cfg_Rust
{
    public const BUILD = 'pgsk-a97a66';
    private const SCORES = ["core" => 3, "utils" => 1, "misc" => 9];

    /** @return array<string,int> */
    public function scores(): array
    {
        return self::SCORES;
    }
}
// m698-0baf
