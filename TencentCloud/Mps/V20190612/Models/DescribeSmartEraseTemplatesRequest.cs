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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class DescribeSmartEraseTemplatesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Filtering condition for the unique identifier of the smart erasing template. Length limit of the array: 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definitions")]
        public long?[] Definitions{ get; set; }

        /// <summary>
        /// Pagination offset. Default value: 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// Number of returned entries. Default value: 10. Maximum value: 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// Filtering conditions for template type. If this parameter is not specified, all templates are returned. Valid values:
        /// * Preset: system preset template.
        /// * Custom: user-defined template.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Erasing type filtering conditions for the smart erasing template.
        /// - subtitle: subtitle removal.
        /// - watermark: watermark removal.
        /// - privacy: privacy protection.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EraseType")]
        public string EraseType{ get; set; }

        /// <summary>
        /// Filtering condition for the smart erasing template name. Length limit: 64 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Definitions.", this.Definitions);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "EraseType", this.EraseType);
            this.SetParamSimple(map, prefix + "Name", this.Name);
        }
    }
}

