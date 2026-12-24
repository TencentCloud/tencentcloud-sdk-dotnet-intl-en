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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class CustomGuardrailFieldMappingPatch : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Partial update: Omit this field to retain the original value. If explicitly specified, it must meet the enumeration and conditional required constraints. Required. Dot-separated object path of the matched field, for example, decision or result.blocked. Array indexes, JSONPath, and wildcards are not supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitFieldPath")]
        public string HitFieldPath{ get; set; }

        /// <summary>
        /// <p>Partial update: Omit this field to retain the original value. If explicitly specified, it must meet the enumeration and conditional required constraints. Required. The API type is string. You can enter a JSON string, number, or boolean scalar text. Non-empty plain text such as block is also accepted and normalized to a JSON string. Example: block or "block" matches a string, true matches a boolean, and 0 matches a number. null, objects, arrays, and blank text are not supported. Different types are not considered as normal misses.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitValue")]
        public string HitValue{ get; set; }

        /// <summary>
        /// <p>Partial update: Omit this field to retain the original value. If explicitly specified, it must meet the enumeration and conditional required constraints. Required when BlockMessageMode=response, for example, message or result.message. The read result must be a string of 1 to 512 characters. Otherwise, the fallback text is used.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MessageFieldPath")]
        public string MessageFieldPath{ get; set; }

        /// <summary>
        /// <p>Partial update: Omit this field to retain the original value. If explicitly specified, it must meet the enumeration and conditional required constraints. Required when RewriteEnabled=true, for example, content.body. Only the output is read for moderation. If the field exists, replace takes priority regardless of whether the matched value is equal. The JSON replacement value must be complete business JSON. For SSE, it must be a complete event text ending with a blank line, replacing the current unsent event_batch, not the entire stream or a TCP chunk. Input is not replaced.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RewriteFieldPath")]
        public string RewriteFieldPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HitFieldPath", this.HitFieldPath);
            this.SetParamSimple(map, prefix + "HitValue", this.HitValue);
            this.SetParamSimple(map, prefix + "MessageFieldPath", this.MessageFieldPath);
            this.SetParamSimple(map, prefix + "RewriteFieldPath", this.RewriteFieldPath);
        }
    }
}

