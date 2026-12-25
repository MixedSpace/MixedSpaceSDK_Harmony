/*===============================================================================
Copyright (C) 2023 Immersal - Part of Hexagon. All Rights Reserved.

This file is part of the Immersal SDK.

The Immersal SDK cannot be copied, distributed, or made available to
third-parties for commercial purposes without written permission of Immersal Ltd.

Contact sales@immersal.com for licensing requests.
===============================================================================*/

namespace MixedSpace
{
    /// <summary>
    /// Pure authorization orchestration: picks the platform's native entry and
    /// interprets status codes. No DllImport here — xrloc bindings live in
    /// MixedSpaceXrLocNative.
    /// </summary>
    internal static class MixedSpaceNativeAuthorization
    {
        /// <summary>
        /// Returns true only for native status zero; loading failures propagate to runtime diagnostics.
        /// The selected xrloc server profile is re-asserted before verifying:
        /// the Editor cloud binding path can run before SDK initialization, so startup-time
        /// configuration alone cannot cover it.
        /// </summary>
        internal static bool Validate(string developerToken, int xrLocServerId)
        {
            if (string.IsNullOrWhiteSpace(developerToken))
            {
                MixedSpaceLogger.LogError("[TOKEN_MISSING] Token 验证失败：未配置 Developer Token。");
                return false;
            }
            int serverStatus = MixedSpaceXrLocNative.SetServer(xrLocServerId);
            if (serverStatus != 0)
                MixedSpaceLogger.LogWarning($"XrLoc server selection rejected: status={serverStatus}");
            int status = MixedSpaceXrLocNative.VerifyDeveloperToken(developerToken);
            if (status == 0) return true;
            MixedSpaceLogger.LogError($"[TOKEN_VALIDATION_FAILED] Token 验证失败：原生返回 status={status}，请检查 Token、网络连接和服务器环境。");
            return false;
        }
    }
}
