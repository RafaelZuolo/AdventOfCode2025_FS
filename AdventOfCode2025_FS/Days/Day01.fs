namespace Days

open System

[<AutoOpen>]
module Day01 =

    let startingPosition = 50

    type Direction =
        | Left
        | Right

    type Turns = Turns of int

    type ZeroLandingsCountAndLandingPosition = int * int
    type ZeroPassesCountAndCurrentPosition = int * int

    type Rotation =
        private
            { Direction: Direction
              Turns: int }

    module Rotation =
        let createRotation (rotation: string) =
            let direction =
                match rotation[0] with
                | 'L' -> Left
                | 'R'
                | _ -> Right

            let turns = rotation[1..] |> int

            if turns < 0 then
                raise (ArgumentException "turn cannot be negative")
            else
                { Direction = direction; Turns = turns }

    let normalizePosition position = position % 100

    let rotateAndCountZeroLandings (currentCounter: ZeroLandingsCountAndLandingPosition) rotation =
        let (zeroCount, position) = currentCounter

        let nextPosition =
            match rotation.Direction with
            | Left -> normalizePosition (position - rotation.Turns)
            | Right -> normalizePosition (position + rotation.Turns)

        match nextPosition with
        | 0 -> ZeroLandingsCountAndLandingPosition(zeroCount + 1, nextPosition)
        | _ -> ZeroLandingsCountAndLandingPosition(zeroCount, nextPosition)

    [<TailCall>]
    let rec rotateAndCountZeroPassings (currentCounter: ZeroPassesCountAndCurrentPosition) rotation =
        if rotation.Turns = 0 then
            currentCounter
        else
            let (zeroPassings, position) = currentCounter

            let nextPosition =
                match rotation.Direction with
                | Left -> normalizePosition (position - 1)
                | Right -> normalizePosition (position + 1)

            match nextPosition with
            | 0 ->
                rotateAndCountZeroPassings
                    (ZeroPassesCountAndCurrentPosition(zeroPassings + 1, nextPosition))
                    { rotation with
                        Turns = rotation.Turns - 1 }
            | _ ->
                rotateAndCountZeroPassings
                    (ZeroPassesCountAndCurrentPosition(zeroPassings, nextPosition))
                    { rotation with
                        Turns = rotation.Turns - 1 }

    let solvePart1 (input: string) =
        let (zerosLandings, _) =
            input.Trim().Split('\n')
            |> Array.map Rotation.createRotation
            |> Array.fold rotateAndCountZeroLandings (0, startingPosition)

        sprintf "%d" zerosLandings

    let solvePart2 (input: string) =
        let (zerosPassing, _) =
            input.Trim().Split('\n')
            |> Array.map Rotation.createRotation
            |> Array.fold rotateAndCountZeroPassings (0, startingPosition)

        sprintf "%d" zerosPassing
