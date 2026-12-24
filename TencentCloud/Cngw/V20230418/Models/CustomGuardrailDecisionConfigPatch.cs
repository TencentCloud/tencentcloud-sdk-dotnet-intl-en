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

    public class CustomGuardrailDecisionConfigPatch : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Partial update: Omit this field to retain the original value. If explicitly specified, it must meet the enumeration and conditional required constraints. Only field_mapping (custom field mapping) is supported and must be explicitly specified. standard_v2, empty strings, or null are not allowed. This only determines how the review response is parsed. The gateway still encapsulates the review request using the unified Schema 2.0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContractMode")]
        public string ContractMode{ get; set; }

        /// <summary>
        /// <p>Partial update: Omit this field to retain the original value. If explicitly specified, it must meet the enumeration and conditional required constraints. You must explicitly specify default or response. default uses BlockMessage. response uses FieldMapping.MessageFieldPath to read the message. If the value is missing or invalid, the default text is used. When set to default, BlockMessage is required. When set to response, MessageFieldPath is required.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockMessageMode")]
        public string BlockMessageMode{ get; set; }

        /// <summary>
        /// <p>Partial update: Omit this field to retain the original value. If explicitly specified, it must meet the enumeration and conditional required constraints. Default/fallback block message, 1 to 512 characters in length. It does not replace the Body. Required and cannot be blank when BlockMessageMode=default. It can be omitted when response mode is used for creation or draft testing, and the backend adds a system fallback message. When modifying, omit this field to retain the original value. An explicit empty value is not used to clear the message.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockMessage")]
        public string BlockMessage{ get; set; }

        /// <summary>
        /// <p>Partial update: Omit this field to retain the original value. If explicitly specified, it must meet the enumeration and conditional required constraints. Whether to allow output content replacement. Defaults to false when omitted. When enabled and RewriteFieldPath is configured, if the field exists in the output moderation response, replace takes priority. It does not require HitFieldPath/HitValue to match, nor does it require the engine decision=replace. Only when the replacement field does not exist is the hit rule processed. Input is never replaced. observe only records and does not block or replace. An invalid replacement body is a moderation exception. For streaming, only the current unsent batch is replaced. Content that has already been sent cannot be withdrawn.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RewriteEnabled")]
        public bool? RewriteEnabled{ get; set; }

        /// <summary>
        /// <p>Partial update: Omit this field to retain the original value. If explicitly specified, it must meet the enumeration and conditional required constraints. Response field mapping required for custom mode. HitFieldPath and HitValue are required. When output replacement is enabled and the replacement field exists, replace takes priority. Otherwise, the hit field must exist and be a valid scalar of the same type. If the values are equal, block is applied. If they are not equal, allow is applied. A missing or invalid hit field is an invalid moderation response and cannot be treated as a safe pass.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FieldMapping")]
        public CustomGuardrailFieldMappingPatch FieldMapping{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ContractMode", this.ContractMode);
            this.SetParamSimple(map, prefix + "BlockMessageMode", this.BlockMessageMode);
            this.SetParamSimple(map, prefix + "BlockMessage", this.BlockMessage);
            this.SetParamSimple(map, prefix + "RewriteEnabled", this.RewriteEnabled);
            this.SetParamObj(map, prefix + "FieldMapping.", this.FieldMapping);
        }
    }
}

