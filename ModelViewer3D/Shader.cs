using System;
using System.Numerics;
using Silk.NET.OpenGL;

namespace ModelViewer3D;

public class Shader
{
    private readonly GL _gl;
    public uint Handle {get;}

    public Shader(GL gl, string vertexSource, string fragmentSource)
    {
        _gl = gl;


        //Compile the shaders
        uint vertexShader = CompileShader(ShaderType.VertexShader, vertexSource);
        uint fragmentShader = CompileShader(ShaderType.FragmentShader, fragmentSource);

        //Link them to an executeable program
        Handle = _gl.CreateProgram();
        _gl.AttachShader(Handle, vertexShader);
        _gl.AttachShader(Handle, fragmentShader);
        _gl.LinkProgram(Handle);
        

        //Check for linking errors
        _gl.GetProgram(Handle, ProgramPropertyARB.LinkStatus, out int status);
        if(status == 0)
        {
            throw new Exception($"Error in linking shader program: {_gl.GetProgramInfoLog(Handle)}");
        }

        //Cleanup shaders after linking them up
        _gl.DetachShader(Handle, vertexShader);
        _gl.DetachShader(Handle, fragmentShader);
        _gl.DeleteShader(vertexShader);
        _gl.DeleteShader(fragmentShader);
    }

    public void Use()
    {
        _gl.UseProgram(Handle);
    }



    //Send 4x4 matrix to the shader
    public unsafe void SetMatrix4(string name, Matrix4x4 matrix)
    {
        int location = _gl.GetUniformLocation(Handle, name);
        if (location != -1)
        {
            _gl.UniformMatrix4(location, 1, false, (float*)&matrix);
        }
    }


    //Send 3D vector to the shader
    public void SetVector3(string name, Vector3 value)
    {
        int location = _gl.GetUniformLocation(Handle, name);
        if (location != -1)
        {
            _gl.Uniform3(location, value.X, value.Y, value.Z);
        }
    }

    public uint CompileShader(ShaderType type, string source)
    {
        uint shader = _gl.CreateShader(type);
        _gl.ShaderSource(shader, source);
        _gl.CompileShader(shader);

        _gl.GetShader(shader, ShaderParameterName.CompileStatus, out int status);
        if (status == 0)
        {
            throw new Exception($"{type} compile error: {_gl.GetShaderInfoLog(shader)}");
        }
        return shader;
    }

    public void Dispose()
    {
        _gl.DeleteProgram(Handle);
    }


}
