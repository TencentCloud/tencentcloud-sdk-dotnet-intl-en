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

    public class AssetItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Asset type (required, case-insensitive, and the server automatically converts it to uppercase). Source: Items[].AssetType returned by SearchAsset</p><p>Valid values:</p><ul><li>CATALOG: catalog</li><li>SCHEMA: schema</li><li>VOLUME: volume</li><li>TABLE: table</li><li>VIEW: view</li><li>FUNCTION: function</li><li>MODEL: model</li><li>MODEL_VERSION: model version</li><li>NOTEBOOK_FILE: notebook</li><li>DASHBOARD: dashboard</li><li>CHAT_BI: ChatBI space</li><li>FILE: file</li><li>FOLDER: folder</li><li>GIT_FOLDER: Git folder</li><li>SQL_FILE: SQL file</li><li>WORKFLOW: workflow</li><li>SCIENCE_EXPERIENCE: experiment</li><li>SCIENCE_ML_SERVER: model service</li><li>JOB: offline data ingestion task</li><li>STREAM_TASK: real-time data ingestion task</li><li>AGENT: agent</li><li>METRIC: metric</li><li>SEMANTIC_MODEL: semantic model</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// Global asset ID (required). Source: Items[].AssetGuid returned by SearchAsset.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetGuid")]
        public string AssetGuid{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "AssetGuid", this.AssetGuid);
        }
    }
}

