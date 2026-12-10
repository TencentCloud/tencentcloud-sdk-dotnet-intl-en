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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class ItemNames : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyName")]
        public string KeyName{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyType")]
        public long? KeyType{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyPrompt")]
        public string KeyPrompt{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyExpectedValue")]
        public string KeyExpectedValue{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyAuditPrompt")]
        public string KeyAuditPrompt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KeyName", this.KeyName);
            this.SetParamSimple(map, prefix + "KeyType", this.KeyType);
            this.SetParamSimple(map, prefix + "KeyPrompt", this.KeyPrompt);
            this.SetParamSimple(map, prefix + "KeyExpectedValue", this.KeyExpectedValue);
            this.SetParamSimple(map, prefix + "KeyAuditPrompt", this.KeyAuditPrompt);
        }
    }
}

