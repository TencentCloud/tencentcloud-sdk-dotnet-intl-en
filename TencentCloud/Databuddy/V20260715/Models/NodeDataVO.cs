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

    public class NodeDataVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Data source ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceId")]
        public string DatasourceId{ get; set; }

        /// <summary>
        /// Data source name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatasourceName")]
        public string DatasourceName{ get; set; }

        /// <summary>
        /// Data directory name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogName")]
        public string CatalogName{ get; set; }

        /// <summary>
        /// Library ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseId")]
        public string DatabaseId{ get; set; }

        /// <summary>
        /// Library name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DatabaseName")]
        public string DatabaseName{ get; set; }

        /// <summary>
        /// Table ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableId")]
        public string TableId{ get; set; }

        /// <summary>
        /// Table name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// Table Chinese name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableNameCn")]
        public string TableNameCn{ get; set; }

        /// <summary>
        /// Table description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableDesc")]
        public string TableDesc{ get; set; }

        /// <summary>
        /// Table type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableType")]
        public string TableType{ get; set; }

        /// <summary>
        /// Whether it is the primary table
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainNode")]
        public bool? MainNode{ get; set; }

        /// <summary>
        /// Field list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColList")]
        public ColVO[] ColList{ get; set; }

        /// <summary>
        /// Expression list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpressionList")]
        public ExpressionVO[] ExpressionList{ get; set; }

        /// <summary>
        /// Access type: 0-PLATFORM
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public long? AccessType{ get; set; }

        /// <summary>
        /// Source type: 0-Data table 1-Logical view
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceCategory")]
        public long? SourceCategory{ get; set; }

        /// <summary>
        /// Logical view ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicalViewId")]
        public string LogicalViewId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DatasourceId", this.DatasourceId);
            this.SetParamSimple(map, prefix + "DatasourceName", this.DatasourceName);
            this.SetParamSimple(map, prefix + "CatalogName", this.CatalogName);
            this.SetParamSimple(map, prefix + "DatabaseId", this.DatabaseId);
            this.SetParamSimple(map, prefix + "DatabaseName", this.DatabaseName);
            this.SetParamSimple(map, prefix + "TableId", this.TableId);
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamSimple(map, prefix + "TableNameCn", this.TableNameCn);
            this.SetParamSimple(map, prefix + "TableDesc", this.TableDesc);
            this.SetParamSimple(map, prefix + "TableType", this.TableType);
            this.SetParamSimple(map, prefix + "MainNode", this.MainNode);
            this.SetParamArrayObj(map, prefix + "ColList.", this.ColList);
            this.SetParamArrayObj(map, prefix + "ExpressionList.", this.ExpressionList);
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamSimple(map, prefix + "SourceCategory", this.SourceCategory);
            this.SetParamSimple(map, prefix + "LogicalViewId", this.LogicalViewId);
        }
    }
}

