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

    public class CreateCatalogRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// catalog name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// catalog type. Valid values: TABLE, MODEL, and VOLUME.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Unique workspace id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkspaceId")]
        public string WorkspaceId{ get; set; }

        /// <summary>
        /// Description.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Comment")]
        public string Comment{ get; set; }

        /// <summary>
        /// connection ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionId")]
        public string ConnectionId{ get; set; }

        /// <summary>
        /// Data catalog source. This parameter is optional (a new field in the integrated version). Valid values refer to CatalogSourceEnum: METALAKE (professional edition)/CONNECTION (analysis edition). If this parameter is not specified, METALAKE is used by default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }

        /// <summary>
        /// Name of the data catalog or database on the connection side. This parameter is required for three-part data sources and optional for two-part data sources (such as MySQL). For three-part data sources with MySQL kernel (such as Doris/StarRocks/TChouse-D), enter the external catalog name. For three-part data sources with PG kernel (such as PostgreSQL/Tencent PG/GaussDB/Hologres), enter the databaseName. For two-part data sources such as MySQL, leave this parameter empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionCatalogName")]
        public string ConnectionCatalogName{ get; set; }

        /// <summary>
        /// Automatic metadata collection configuration. This parameter is optional. It applies only to the original API for creating a CONNECTION direct-connect catalog and does not participate in the catalog creation logic. The behavior is determined by the presence of the outer message: If not specified, the previous behavior is retained, and only the catalog is created without creating a collection task. If specified and the configuration is valid, a collection task is created after the catalog is created successfully, and the task runs once immediately. Explicitly passing {} is an invalid configuration, but it does not block catalog creation or roll back the catalog. The catalog is retained and no collection task is created. Automatic collection results do not extend CreateCatalogRsp; the response still returns only CatalogId.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoCollectConfig")]
        public CatalogAutoCollectConfig AutoCollectConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "WorkspaceId", this.WorkspaceId);
            this.SetParamSimple(map, prefix + "Comment", this.Comment);
            this.SetParamSimple(map, prefix + "ConnectionId", this.ConnectionId);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
            this.SetParamSimple(map, prefix + "ConnectionCatalogName", this.ConnectionCatalogName);
            this.SetParamObj(map, prefix + "AutoCollectConfig.", this.AutoCollectConfig);
        }
    }
}

