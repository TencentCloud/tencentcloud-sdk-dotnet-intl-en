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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class CreateCatalogRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// id of the newly created data directory.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogId")]
        public string CatalogId{ get; set; }

        /// <summary>
        /// Indicates whether the collection task is configured properly. The value is `true` only when the task is confirmed to be persisted; it is `false` when the task is not enabled, fails to be created, or cannot be confirmed. This field does not include the first execution result, and the directory creation result is not affected by this field.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaCollectTaskConfigured")]
        public bool? MetaCollectTaskConfigured{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CatalogId", this.CatalogId);
            this.SetParamSimple(map, prefix + "MetaCollectTaskConfigured", this.MetaCollectTaskConfigured);
        }
    }
}

