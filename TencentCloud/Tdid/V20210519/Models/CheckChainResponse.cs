/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Tdid.V20210519.Models
{
    using System.Collections.Generic;

    public class CheckChainResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Whether you are the owner of the consortium. `1`: Yes; `0`: No.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleType")]
        public long? RoleType{ get; set; }

        /// <summary>
        /// The chain ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChainId")]
        public string ChainId{ get; set; }

        /// <summary>
        /// The application name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// The unique request ID, which is returned for each request. RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RoleType", this.RoleType);
            this.SetParamSimple(map, prefix + "ChainId", this.ChainId);
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

