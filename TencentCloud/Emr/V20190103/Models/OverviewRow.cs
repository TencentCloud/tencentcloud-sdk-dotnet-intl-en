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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class OverviewRow : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Table name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Table")]
        public string Table{ get; set; }

        /// <summary>
        /// Number of read requests.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadRequestCount")]
        public float? ReadRequestCount{ get; set; }

        /// <summary>
        /// Number of write requests.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WriteRequestCount")]
        public float? WriteRequestCount{ get; set; }

        /// <summary>
        /// Size of the current MemStore.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemstoreSize")]
        public float? MemstoreSize{ get; set; }

        /// <summary>
        /// Size of the StoreFile in the current region.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoreFileSize")]
        public float? StoreFileSize{ get; set; }

        /// <summary>
        /// Regions. Click to jump.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operation")]
        public string Operation{ get; set; }

        /// <summary>
        /// Number of StoreFiles.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StoreFileNum")]
        public float? StoreFileNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Table", this.Table);
            this.SetParamSimple(map, prefix + "ReadRequestCount", this.ReadRequestCount);
            this.SetParamSimple(map, prefix + "WriteRequestCount", this.WriteRequestCount);
            this.SetParamSimple(map, prefix + "MemstoreSize", this.MemstoreSize);
            this.SetParamSimple(map, prefix + "StoreFileSize", this.StoreFileSize);
            this.SetParamSimple(map, prefix + "Operation", this.Operation);
            this.SetParamSimple(map, prefix + "StoreFileNum", this.StoreFileNum);
        }
    }
}

