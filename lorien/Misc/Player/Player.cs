
using System;
using Godot;
using Dictionary = Godot.Collections.Dictionary;
using Array = Godot.Collections.Array;


public class Player : CharacterBody2D
{
	 
	// -------------------------------------------------------------------------------------------------
	[Export] public float speed = 600;
	[Export] public float jumpPower = 1000;
	[Export] public float gravity = 60;
	
	@onready AnimatedSprite2D _sprite = GetNode("AnimatedSprite2D");
	@onready CollisionShape2D _colShapeNormal = GetNode("CollisionShapeNormal");
	@onready CollisionShape2D _colShapeCrouching = GetNode("CollisionShapeCrouching");
	
	// -------------------------------------------------------------------------------------------------
	public void _PhysicsProcess(float delta)
	{  
		bool isCrouching  = false;
		velocity.y += gravity;
		if(Input.IsActionPressed("player_crouch"))
		{
			isCrouching = true;
			_sprite.Play("crouch");
		}
		else if(Input.IsActionPressed("player_move_left"))
		{
			velocity.x = -speed
			_sprite.Play("walk");
			_sprite.flip_h = true;
		}
		else if(Input.IsActionPressed("player_move_right"))
		{
			velocity.x = speed;
			_sprite.Play("walk");
			_sprite.flip_h = false;
		}
		else if(IsOnFloor())
		{
			velocity.x = 0;
			_sprite.Play("idle");
	
		}
		if(IsOnFloor() && Input.IsActionJustPressed("player_jump"))
		{
			velocity.y -= jumpPower;
			_sprite.Play("jump");
	
		}
		_colShapeCrouching.disabled = !is_crouching;
		_colShapeNormal.disabled = isCrouching;
	
		MoveAndSlide();
	
	// -------------------------------------------------------------------------------------------------
	}
	
	public void Reset(Vector2 globalPos)
	{  
		globalPosition = globalPos;
		velocity = Vector2.ZERO;
	
	
	}
	
	
	
}