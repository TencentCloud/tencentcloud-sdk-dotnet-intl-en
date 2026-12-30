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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class PlatformMiddlewareEnvItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Variable name, consisting of 1–63 letters, digits, and underscores, and cannot start with a digit.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// <p>Variable value. Required and non-empty for plaintext; required for creating encrypted variables, and can be omitted or left empty when updating to keep the original ciphertext. A single value can be up to 5 KB (UTF-8 bytes).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// <p>Indicates whether to store the variable in encrypted form. This cannot be modified after creation. To change it, delete the variable and create it again with the new type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSecret")]
        public bool? IsSecret{ get; set; }

        /// <summary>
        /// <p>When renaming an encrypted variable, enter the original variable name to keep the original ciphertext.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceKey")]
        public string SourceKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "IsSecret", this.IsSecret);
            this.SetParamSimple(map, prefix + "SourceKey", this.SourceKey);
        }
    }
}

