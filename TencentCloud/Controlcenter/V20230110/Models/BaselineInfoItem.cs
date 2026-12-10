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

namespace TencentCloud.Controlcenter.V20230110.Models
{
    using System.Collections.Generic;

    public class BaselineInfoItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Specifies the unique identifier for account factory baseline item, can only contain english letters, digits, and @, ,._[]-:()()[]+=., with a length of 2-128 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Identifier")]
        public string Identifier{ get; set; }

        /// <summary>
        /// Account factory baseline item configuration. different baseline item configuration parameters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Configuration")]
        public string Configuration{ get; set; }

        /// <summary>
        /// Specifies the number of accounts for baseline applications.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplyCount")]
        public long? ApplyCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Identifier", this.Identifier);
            this.SetParamSimple(map, prefix + "Configuration", this.Configuration);
            this.SetParamSimple(map, prefix + "ApplyCount", this.ApplyCount);
        }
    }
}

